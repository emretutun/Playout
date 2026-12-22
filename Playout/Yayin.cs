using System.Diagnostics;
namespace Playout;

public enum Durum { Kapali, Yayinda, Yedekte, Bekliyor }

/// <summary>Motorun arayuze verdigi anlik goruntu. Arayuz kilit beklemeden okur.</summary>
public sealed record Anlik(Durum Durum, Oge? Oge, Oge? Siradaki, double Bitis, bool VizBagli, bool Ekranda = true)
{
    /// <summary>Canli satir planlanan suresini kac saniye asti.</summary>
    public double Asim => Durum == Durum.Yayinda && Oge?.Tur == Tur.Canlı ? Math.Max(0, Yayin.Zaman() - Bitis) : 0;
    public double Kalan => Oge == null ? 0 : Math.Max(0, Bitis - Yayin.Zaman());
}

/// <summary>
/// Yayin motoru: iki SoftClip oynatici (A/B) arasinda keser. Yalnizca video verir, yalnizca arka katmani kullanir;
/// orta ve on katman anakumanda ile rejinindir. Arka katmana baska sahne (kelebek, sponsor) girerse onu atmaz, kalkinca geri doner.
/// Canli satir operator bitirene kadar surer; bu bilgisayarda kamera girisi olmadigi icin yerine temsili goruntu doner.
/// Sabit saatli satiri bekler, boslukta yedek videoyu dondurur, Viz koparsa yeniden baglanip surdurur.
/// </summary>
public sealed class Yayin : IDisposable
{
    internal const string Video = "/000_WORK/PLAYOUT_VIDEO";
    const string Arka = "RENDERER*BACK_LAYER", Sahne = "SCENE*" + Video;
    const double Hazirlik = 0.20;       // siradaki klip kesmeden bu kadar once arkada baslar
    const double EnKisaBosluk = 1.0;    // bundan kisa boslukta yedege gecilmez, satir biraz erken girer
    const double OnHazirlik = 5;        // otomatik baslatmadan bu kadar once Viz yayina hazirlanir
    const int EnCokHata = 5;            // art arda bu kadar toparlanma denemesi bosa giderse yayin kapanir

    readonly VizBaglanti viz;
    readonly YayinKaydi? kayit;
    readonly object kilit = new();
    readonly System.Threading.Timer saat;

    volatile Oge[] liste = Array.Empty<Oge>();
    volatile Anlik anlik = new(Durum.Kapali, null, null, 0, false);

    // Asagidakiler yalnizca kilit altinda degisir
    Durum durum; Oge? simdi, hazir, bekleyen;
    char onde = 'A'; bool sahneler, vizBagli, kopuk, ekranda = true; string sahneNo = "";
    string sonKusak = "";
    double hazirSure, klipBitis;        // ondeki klibin sonu; canli satirda goruntu bittikce bastan doner
    double hazirAn, bitis, kesAn, sonrakiDeneme, sonrakiBakis; DateTime kesSaat; int hataSayisi;
    (Oge Oge, string Saat)? atlanan;    // hazirlanirken DURDUR'a basilan satir yeniden baslamasin

    public bool Dongu { get; set; }
    public bool SaatindeKes { get; set; }
    /// <summary>Yayin kapaliyken de sabit saati gelen satir kendiliginden baslar.</summary>
    public bool Otomatik { get; set; }
    public Oge? Yedek { get; set; }
    /// <summary>Canli satirda donen temsili goruntu; yoksa ekran siyah kalir.</summary>
    public Oge? CanliGoruntu { get; set; }
    /// <summary>Saat kaynagi; testlerde gece yarisini denemek icin degistirilir.</summary>
    public Func<DateTime> Simdiki { get; set; } = () => DateTime.Now;
    public event Action<string>? Kayit;
    public event Action? Degisti;
    public Anlik Anlik => anlik;

    public Yayin(YayinKaydi? kayit = null, int port = 6100)
    {
        this.kayit = kayit; viz = new(port);
        saat = new(_ => Tik(), null, 20, 20);
    }

    public static double Zaman() => Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency;
    public void ListeVer(IEnumerable<Oge> l) => liste = l.ToArray();

    // ---- Komutlar ----

    /// <summary>Satiri hemen yayina verir.</summary>
    public void Baslat(Oge o) => Komut(() =>
    {
        o.Kontrol();
        if (o.Sorun != "") throw new InvalidOperationException($"{o.Baslik}: {o.Sorun}");
        YayinaHazirlan(); HemenVer(o, Durum.Yayinda);
    });

    /// <summary>Siradaki sabit saatli satiri bekler; o zamana kadar yedek video doner.</summary>
    public void SaatliBaslat() => Komut(() =>
    {
        atlanan = null;
        var o = SaatliSatir() ?? throw new InvalidOperationException("Listede saati gelmemiş, sabit saatli satır yok.");
        YayinaHazirlan(); BoslugaGec(o);
    });

    /// <summary>Yayin kapaliyken saati yaklasan satir icin Viz'i hazirlar; satir tam saatinde girer.</summary>
    void OtomatikBasla()
    {
        if (!Otomatik || Zaman() < sonrakiDeneme && !vizBagli) return;
        if (SaatliSatir() is not { } o || Planlayici.SaateKalan(o, Simdiki()) > OnHazirlik) return;
        try { YayinaHazirlan(); EkraniBosalt(); }
        catch (Exception e) when (e is IOException or InvalidOperationException)
        {
            sonrakiDeneme = Zaman() + 1; Kayit?.Invoke($"HATA: {o.Saat} {o.Baslik} otomatik başlatılamadı: {e.Message}");
            throw;
        }
        bekleyen = o; durum = Durum.Bekliyor;
        Kayit?.Invoke($"OTOMATIK: {o.Saat} {o.Baslik} hazırlanıyor");
    }

    /// <summary>Saati en yakinda gelecek satir; yoksa null.</summary>
    public Oge? SaatliSatir()
    {
        var an = Simdiki(); var a = atlanan;
        return liste.Where(x => x.Sorun == "" && x.Saat != "" && !(a is { } y && y.Oge == x && y.Saat == x.Saat) && Planlayici.SaateKalan(x, an) > EnKisaBosluk).MinBy(x => Planlayici.SaateKalan(x, an));
    }

    public void Sonraki() => Komut(() =>
    {
        if (durum == Durum.Kapali) return;
        var s = durum == Durum.Yayinda ? SonrakiSatir(simdi) : bekleyen;
        bool erken = s != null && Planlayici.SaateKalan(s, Simdiki()) > EnKisaBosluk, yarin = erken && s!.AkisGunu > Simdiki().Date;
        if (durum == Durum.Yayinda && (yarin || Canli && (erken || s == null && YedekVar))) { BoslugaGec(s); return; }   // siradakinin saati beklenir
        if (yarin) throw new InvalidOperationException($"Sıradaki satır yarının akışında ({s!.Baslik}), saati gelince girecek.");
        if (s != null) HemenVer(s, Durum.Yayinda); else Bitir("DURDU");
    });

    public void Durdur() => Komut(() =>
    {
        if (bekleyen != null) atlanan = (bekleyen, bekleyen.Saat);
        Bitir("DURDU");
    });

    public void SahneleriKur() => Komut(() =>
    {
        if (durum != Durum.Kapali) throw new InvalidOperationException("Önce yayını durdurun.");
        Kayit?.Invoke(new SahneKurucu(viz).EksikseKur());
        sahneler = false;
    });

    void Komut(Action a)
    {
        lock (kilit) { try { a(); } catch (IOException) { VizGitti(); throw; } finally { Yayinla(); } }
        Degisti?.Invoke();
    }

    // ---- Zamanlama ----

    void Tik()
    {
        if (!Monitor.TryEnter(kilit)) return;
        bool degisti = false;
        try
        {
            var once = (durum, simdi, kopuk);
            try
            {
                if (kopuk) Toparlan();
                else if (durum == Durum.Kapali) { OtomatikBasla(); if (durum == Durum.Kapali) BagliMi(); }
                else Ilerle();
            }
            catch (Exception e)
            {
                if (e is IOException) VizGitti();
                if (durum != Durum.Kapali)
                {
                    kopuk = true; sonrakiDeneme = Zaman() + 2;
                    Kayit?.Invoke($"HATA: {e.Message} (yeniden denenecek)");
                    if (++hataSayisi >= EnCokHata && e is not IOException) { Kapat(); Kayit?.Invoke("HATA: yayın toparlanamadı ve durduruldu."); }
                }
            }
            degisti = once != (durum, simdi, kopuk);
            Yayinla();
        }
        finally { Monitor.Exit(kilit); }
        if (degisti) Degisti?.Invoke();
    }

    void Ilerle()
    {
        bool canli = Canli;
        if (canli) GoruntuDondur();
        if (durum != Durum.Bekliyor && (canli ? klipBitis : bitis) - Zaman() > 0.6 && Zaman() >= sonrakiBakis) KatmanaBak(false);
        var an = Simdiki();
        double kalan = durum == Durum.Bekliyor || canli && !simdi!.OtomatikBitir ? double.MaxValue : bitis - Zaman();
        Oge? hedef; double sure; Durum yeni = Durum.Yayinda;

        if (durum == Durum.Yayinda)
        {
            hedef = SonrakiSatir(simdi); sure = kalan;
            if (SaatindeKes && SaatiGelen(an, kalan) is { } g) { hedef = g; sure = Planlayici.SaateKalan(g, an)!.Value; }
            else if (hedef == null)
            {
                if (kalan > 1) BagliMi();
                if (kalan <= 0) { Kayit?.Invoke("LISTE BITTI"); if (YedekVar) BoslugaGec(null); else Bitir(null); }
                return;
            }
            else if (Planlayici.SaateKalan(hedef, an) - kalan > EnKisaBosluk)
            {
                if (kalan <= 0) BoslugaGec(hedef); else if (kalan > 1) BagliMi();
                return;
            }
        }
        else
        {
            if (bekleyen != null && (!liste.Contains(bekleyen) || bekleyen.Sorun != ""))
            {
                Kayit?.Invoke("Beklenen satır listeden çıktı: " + bekleyen.Baslik); bekleyen = null;
            }
            // beklerken listeye daha yakin saatli bir satir yazildiysa o beklenir
            if (Otomatik && SaatliSatir() is { } y && (bekleyen == null || Planlayici.SaateKalan(y, an) < Planlayici.SaateKalan(bekleyen, an))) bekleyen = y;
            if (bekleyen == null && !YedekVar) { Bitir("DURDU"); return; }
            hedef = bekleyen; sure = bekleyen == null ? double.MaxValue : Planlayici.SaateKalan(bekleyen, an) ?? 0;
            if (durum == Durum.Yedekte && kalan < sure) { hedef = Yedek; sure = kalan; yeni = Durum.Yedekte; }
        }

        if (canli && sure > Hazirlik && hazir != simdi) hazir = null;
        if (sure > 1) BagliMi();     // uzun video oynarken de kopmayi fark et
        if (sure <= Hazirlik && hazir != hedef && !Yukle(hedef!)) return;   // dosya acilamadiysa bir sonraki turda baska satir secilir
        if (sure <= 0) Kes(yeni);
    }

    /// <summary>Sonraki satirlardan, su anki bitmeden saati gelecek ilk satir.</summary>
    Oge? SaatiGelen(DateTime an, double kalan)
        => liste.Skip(Array.IndexOf(liste, simdi) + 1).FirstOrDefault(x => x.Sorun == "" && x.Saat != "" && Planlayici.SaateKalan(x, an) is { } k && k > -2 && k < kalan);

    Oge? SonrakiSatir(Oge? o)
    {
        var l = liste; int i = o == null ? -1 : Array.IndexOf(l, o);
        var s = l.Skip(i + 1).FirstOrDefault(x => x.Sorun == "");
        // Basa don: ertesi gune gun degisince gecilir, o zamana kadar ayni gunun akisi doner
        if (!Dongu || o == null || s != null && (s.AkisGunu == o.AkisGunu || s.AkisGunu <= Simdiki().Date)) return s;
        return l.FirstOrDefault(x => x.Sorun == "" && x.AkisGunu == o.AkisGunu);
    }

    bool Canli => durum == Durum.Yayinda && simdi?.Tur == Tur.Canlı;

    void GoruntuDondur()
    {
        if (klipBitis - Zaman() > Hazirlik) return;
        if (hazir == null) Yukle(simdi!); else if (hazir == simdi && klipBitis <= Zaman()) OneAl();
    }

    bool YedekVar => Yedek is { } y && File.Exists(y.Dosya) && y.Sure >= 1;

    // ---- Viz ----

    void YayinaHazirlan()
    {
        if (durum == Durum.Kapali) foreach (var o in liste) o.Oynandi = false;
        SahneleriHazirla(true); kopuk = false; hataSayisi = 0;
    }

    /// <param name="devral">Arka katmanda baska sahne varsa yerine gec (yayin baslatilirken).</param>
    void SahneleriHazirla(bool devral)
    {
        if (viz.Gonder("MAIN IS_ON_AIR") != "1") { viz.Gonder("MAIN SWITCH_EXTERNAL"); Thread.Sleep(1500); sahneler = false; }
        vizBagli = true;
        if (!sahneler)
        {
            viz.Gonder("SCENE LOAD " + Video); sahneNo = viz.Gonder(Sahne + "*OBJECT_ID GET"); hazir = null;
            // onceki surumden kalan logo / az sonra sahnesi on katmandaysa kaldirilir
            if (viz.Gonder("RENDERER*FRONT_LAYER GET_OBJECT") != "" && viz.Gonder("FRONT_SCENE*NAME GET") == "PLAYOUT_GRAFIK") viz.Gonder("RENDERER*FRONT_LAYER SET_OBJECT");
            sahneler = true;
        }
        KatmanaBak(devral);
    }

    /// <summary>Video sahnesi arka katmanda mi? Katman bossa geri koyar; baskasinin sahnesi varsa dokunmaz.</summary>
    void KatmanaBak(bool devral)
    {
        sonrakiBakis = Zaman() + 0.25;
        string o = viz.Gonder(Arka + " GET_OBJECT");
        if (o == sahneNo) { ekranda = true; return; }
        string no = viz.Gonder(Sahne + "*OBJECT_ID GET");
        if (no != sahneNo) { sahneler = false; throw new InvalidOperationException("Video sahnesi Viz belleğinden silinmiş"); }
        if (o == "" || devral)
        {
            viz.Gonder($"{Arka} SET_OBJECT {Sahne}");
            if (!ekranda) Kayit?.Invoke("Arka katman boşaldı, video yeniden ekranda.");
            ekranda = true;
        }
        else if (ekranda)
        {
            ekranda = false;
            Kayit?.Invoke($"Arka katmana başka sahne girdi ({viz.Gonder("BACK_SCENE*NAME GET")}). Video görünmüyor, o kalkınca geri gelecek.");
        }
    }

    static string Oynatici(char c) => $"{Sahne}*TREE*$VIDEO_{c}";
    char Arkadaki => onde == 'A' ? 'B' : 'A';

    // Dikkat: SoftClip'te livePlay=0 iken clipFile vermek Viz'i cokertiyor; livePlay hep acik kalir.
    bool Yukle(Oge o)
    {
        var kaynak = o.Tur != Tur.Canlı ? o : CanliGoruntu is { } g && File.Exists(g.Dosya) ? g : null;
        if (kaynak != null && !File.Exists(kaynak.Dosya)) { o.Sorun = "Dosya yok"; Kayit?.Invoke($"ATLANDI: {o.Baslik} (dosya yok)"); return false; }
        string k = Oynatici(Arkadaki);
        hazir = o; hazirSure = kaynak?.Sure ?? 1e9; hazirAn = Zaman();
        if (kaynak == null) { viz.Gonder($"{k}*ACTIVE SET 0"); return true; }
        viz.Gonder($"{k}*TRANSFORMATION*POSITION SET 0 0 -5");
        viz.Gonder($"{k}*ACTIVE SET 1");
        viz.Gonder($"{k}*FUNCTION*SoftClip*live_play_mode SET 1");   // 0 kipinde bu makinede video ilerlemiyor
        viz.Gonder($"{k}*FUNCTION*SoftClip*clipFile SET {kaynak.Dosya.Replace('\\', '/')}");
        hazirAn = Zaman();
        return true;
    }

    /// <summary>Arkada hazir duran klibi one alir.</summary>
    void OneAl()
    {
        string gelen = Oynatici(Arkadaki), giden = Oynatici(onde);
        viz.Gonder($"{gelen}*TRANSFORMATION*POSITION SET 0 0 0");
        viz.Gonder($"{giden}*TRANSFORMATION*POSITION SET 0 0 -5");
        if (hazirSure > 1e8) viz.Gonder($"{giden}*ACTIVE SET 0");
        onde = Arkadaki; hazir = null; klipBitis = hazirAn + hazirSure;
    }

    void Kes(Durum yeni)
    {
        var o = hazir!; OneAl();
        bool ayniCanli = kopuk && o == simdi && Canli;      // Viz geri geldi: canlinin planlanan sonu degismez
        SonuYaz(true);
        bool yedektenYedege = durum == Durum.Yedekte && yeni == Durum.Yedekte;
        simdi = o; durum = yeni; kesAn = Zaman(); kesSaat = Simdiki(); 
        if (!ayniCanli) bitis = (o.Tur == Tur.Canlı ? kesAn : hazirAn) + o.Sure;
        if (yeni == Durum.Yayinda) bekleyen = null;
        hataSayisi = 0;
        if (yeni == Durum.Yayinda) Kayit?.Invoke($"YAYINDA: {o.Baslik}");
        else if (!yedektenYedege) Kayit?.Invoke("YEDEK giriyor" + (bekleyen == null ? "" : $", beklenen: {bekleyen.Saat} {bekleyen.Baslik}"));
    }

    void HemenVer(Oge o, Durum yeni)
    {
        if (!Yukle(o)) throw new InvalidOperationException($"{o.Baslik}: {o.Sorun}");
        Thread.Sleep((int)(Hazirlik * 1000)); Kes(yeni);
    }

    /// <summary>Yedek varsa dondurur, yoksa ekrani bosaltip bekler.</summary>
    void BoslugaGec(Oge? beklenen)
    {
        bekleyen = beklenen;
        if (YedekVar) { HemenVer(Yedek!, Durum.Yedekte); return; }
        SonuYaz(true); simdi = null; hazir = null; durum = Durum.Bekliyor; EkraniBosalt();
        Kayit?.Invoke($"BEKLENIYOR: {beklenen?.Saat} {beklenen?.Baslik} (yedek video yok, ekran boş)");
    }

    void EkraniBosalt()
    {
        if (!sahneler) return;
        foreach (char c in "AB") viz.Gonder($"{Oynatici(c)}*ACTIVE SET 0");
    }

    // ---- Kopma ve kapanis ----

    void VizGitti() { vizBagli = false; sahneler = false; hazir = null; }

    void BagliMi()
    {
        if (Zaman() < sonrakiDeneme) return;
        sonrakiDeneme = Zaman() + 2;
        viz.Gonder("MAIN IS_ON_AIR"); vizBagli = true;
    }

    /// <summary>Viz geri gelince kaldigi satiri bastan, o sirada bitmisse sonrakini verir.</summary>
    void Toparlan()
    {
        if (Zaman() < sonrakiDeneme) return;
        sahneler = false; SahneleriHazirla(false);
        var d = durum; var o = simdi;
        if (d == Durum.Bekliyor) { kopuk = false; EkraniBosalt(); Kayit?.Invoke("Viz geri geldi, bekleme sürüyor."); return; }
        if (d == Durum.Yayinda && Zaman() >= bitis && !(Canli && !simdi!.OtomatikBitir)) o = SonrakiSatir(simdi);
        if (o == null) { kopuk = false; Bitir("LISTE BITTI"); return; }
        Kayit?.Invoke("Viz geri geldi, yayın sürdürülüyor.");
        if (d == Durum.Yayinda && Planlayici.SaateKalan(o, Simdiki()) > EnKisaBosluk && o != simdi) BoslugaGec(o);
        else HemenVer(o, d);
        kopuk = false;
    }

    void SonuYaz(bool oynatildi)
    {
        if (simdi == null) return;
        double oynayan = Canli ? Zaman() - kesAn : Math.Min(Zaman() - kesAn, simdi.Sure);
        bool tam = Zaman() >= bitis - 0.5 && !kopuk;
        if (durum == Durum.Yayinda && oynatildi) simdi.Oynandi = true;
        try { kayit?.Ekle(kesSaat, simdi, oynayan, durum == Durum.Yedekte ? "yedek" : kopuk ? "Viz koptu" : Canli ? "canlı" : tam ? "tam" : "yarıda kesildi"); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { Kayit?.Invoke("Yayın kaydı yazılamadı: " + e.Message); }
    }

    void Kapat() { SonuYaz(true); durum = Durum.Kapali; simdi = hazir = bekleyen = null; kopuk = false; hataSayisi = 0; }

    void Bitir(string? neden)
    {
        if (durum == Durum.Kapali) return;
        Kapat();
        if (neden != null) Kayit?.Invoke(neden);
        EkraniBosalt();
    }

    void Yayinla()
    {
        var s = durum switch { Durum.Kapali => Otomatik ? SaatliSatir() : null, Durum.Yayinda => SonrakiSatir(simdi), _ => bekleyen };
        string k = durum == Durum.Yayinda ? simdi?.Kusak ?? "" : "";
        if (k != sonKusak)
        {
            if (sonKusak != "") Kayit?.Invoke("REKLAM KUŞAĞI bitti: " + sonKusak);
            if (k != "") Kayit?.Invoke("REKLAM KUŞAĞI başladı: " + k);
            sonKusak = k;
        }
        anlik = new(durum, simdi, s, bitis, vizBagli, ekranda);
    }

    public void Dispose()
    {
        saat.Dispose();
        lock (kilit) { try { Bitir("DURDU"); } catch (Exception e) when (e is IOException or InvalidOperationException) { Kayit?.Invoke(e.Message); } viz.Dispose(); }
    }
}
