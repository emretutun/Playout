using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Text.Json;

namespace Playout;

/// <summary>Ana pencere. Görünüm AnaForm.Designer.cs dosyasındadır; burada yalnızca davranış vardır.</summary>
public partial class AnaForm : Form
{
    static readonly Color Yesil = Color.FromArgb(34, 139, 84), Kirmizi = Color.FromArgb(200, 40, 46), Turuncu = Color.FromArgb(214, 138, 30), Gri = Color.FromArgb(75, 80, 92), Mavi = Color.FromArgb(52, 116, 176);
    const string AkisSuzgeci = "Yayın akışı|*.json", VideoSuzgeci = "Video|*.mp4;*.mov;*.mxf;*.avi;*.mkv;*.mpg|Tümü|*.*";

    readonly Yayin yayin = new(new YayinKaydi(Path.Combine(AppContext.BaseDirectory, "kayit")));
    readonly Ayarlar ayar = Ayarlar.Oku();
    readonly BindingList<Oge> liste = new();
    readonly Dictionary<string, Image?> kareler = new();
    Dictionary<Oge, Planlayici.Satir> plan = new();
    readonly AkisDeposu depo;
    static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");
    DateTime gosterilen, yayinGunu;     // tabloda açık olan gün ve motorun oynattığı gün
    DateTime sonDegisiklik;
    bool degisti, hazir, kusakTasi;
    int sonSaniye = -1, tasinan = -1;
    Point basilan;

    public AnaForm() : this(null) { }

    /// <param name="akisKlasoru">Günlük akışların klasörü; boşsa Belgeler\\Playout\\Akislar.</param>
    public AnaForm(string? akisKlasoru)
    {
        InitializeComponent();
        depo = new(akisKlasoru ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Playout", "Akislar"));
        tablo.AutoGenerateColumns = false;
        colTur.ValueType = typeof(Tur);
        colTur.DataSource = Enum.GetValues<Tur>();
        tablo.DataSource = liste;
        typeof(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!.SetValue(tablo, true);
        yayin.Kayit += m => Ui(() => Yaz(m));
        yayin.Degisti += () => Ui(EkraniYenile);
    }

    // ---- Açılış ve kapanış ----

    void AnaForm_Load(object? sender, EventArgs e)
    {
        chkBasaDon.Checked = ayar.BasaDon;
        chkSaatindeKes.Checked = ayar.SaatindeKes;
        chkOtomatik.Checked = yayin.Otomatik = ayar.Otomatik;
        yayinGunu = Bugun;
        EskiListeyiAl();
        GunAc(Bugun);
        // Yedek hiç seçilmemişse (null) listedeki ilk tanıtım kullanılır; "" bilerek kaldırılmış demektir
        YedekAyarla(ayar.Yedek ?? liste.FirstOrDefault(x => x.Tur == Tur.Tanıtım && x.Sorun == "")?.Dosya ?? "");
        liste.ListChanged += (_, a) => { if (a.ListChangedType != ListChangedType.ItemChanged) ListeDegisti(); };
        YayinaVer();
        hazir = true;
        tmrEkran.Start();
        _ = CanliGoruntuHazirla();
    }

    async Task CanliGoruntuHazirla()
    {
        try
        {
            var o = new Oge { Baslik = "Canlı temsili", Dosya = await Klip.CanliTemsili(), Tur = Tur.Tanıtım };
            o.Kontrol(); if (o.Sorun == "") yayin.CanliGoruntu = o;
        }
        catch (Exception h) { Yaz("UYARI: canlı temsili görüntü hazırlanamadı, canlı satırda ekran siyah kalır: " + h.Message); }
    }

    /// <summary>Günlük akışa geçmeden önceki tek listeyi bir kez bugünün akışına kopyalar; eski dosyaya dokunmaz.</summary>
    void EskiListeyiAl()
    {
        string eski = File.Exists(ayar.SonAkis) ? ayar.SonAkis : Path.Combine(AppContext.BaseDirectory, "liste.json");
        try
        {
            if (!depo.Bos || !File.Exists(eski)) return;
            depo.Ver(Bugun, Liste.Oku(eski)); depo.Kaydet(Bugun);
            Yaz("Eski listen bugünün akışına alındı.");
        }
        catch (Exception h) when (h is IOException or JsonException or UnauthorizedAccessException) { Yaz("HATA: eski liste alınamadı: " + h.Message); }
    }

    void AnaForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        tablo.EndEdit();
        if (e.CloseReason == CloseReason.UserClosing && yayin.Anlik.Durum != Durum.Kapali
            && MessageBox.Show(this, "Yayın sürüyor. Kapatırsanız yayın durur.\n\nYine de kapatılsın mı?", "Playout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        { e.Cancel = true; return; }
        if (!Kaydet() && MessageBox.Show(this, "Akış kaydedilemedi. Yine de kapatılsın mı? Son değişiklikler kaybolur.", "Playout", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
        { e.Cancel = true; return; }
        tmrEkran.Stop();
        try { ayar.Yaz(); } catch (Exception h) when (h is IOException or UnauthorizedAccessException) { }
        yayin.Dispose();
    }

    // ---- Günlük akış ----

    DateTime Simdi => yayin.Simdiki();
    DateTime Bugun => Simdi.Date;
    static string GunAdi(DateTime g) => g.ToString("d MMMM dddd", Turkce);

    /// <summary>Bir günün akışını tabloda açar. Yayındaki akış bundan etkilenmez.</summary>
    void GunAc(DateTime gun)
    {
        gun = gun.Date;
        if (hazir) { tablo.EndEdit(); if (!Kaydet()) return; }
        List<Oge> satirlar;
        try { satirlar = depo.Al(gun); }
        catch (Exception h) when (h is IOException or JsonException or UnauthorizedAccessException) { Yaz($"HATA: {GunAdi(gun)} akışı açılamadı: {h.Message}"); dtpGun.Value = gosterilen == default ? Bugun : gosterilen; return; }
        bool once = hazir; hazir = false;
        gosterilen = gun; dtpGun.Value = gun;
        liste.RaiseListChangedEvents = false; liste.Clear(); foreach (var o in satirlar) liste.Add(o);
        liste.RaiseListChangedEvents = true; liste.ResetBindings();
        hazir = once;
        if (hazir) EkraniYenile();
    }

    /// <summary>Motora yayındaki günü ve ertesi günü birlikte verir; gün bitince kendiliğinden ertesi güne geçer.</summary>
    void YayinaVer()
    {
        try { yayin.ListeVer(depo.Al(yayinGunu).Concat(depo.Al(yayinGunu.AddDays(1)))); }
        catch (Exception h) when (h is IOException or JsonException or UnauthorizedAccessException) { Yaz("HATA: akış okunamadı: " + h.Message); }
    }

    /// <summary>Gece yarısından sonra dünün son satırı hâlâ yayındaysa dün, değilse bugün.</summary>
    void GunDegistiMi()
    {
        var a = yayin.Anlik; var g = Bugun;
        foreach (var o in new[] { a.Durum == Durum.Yayinda ? a.Oge : null, a.Durum == Durum.Kapali ? null : a.Siradaki })
            if (o != null && o.AkisGunu != default && o.AkisGunu < g) g = o.AkisGunu;
        if (g == yayinGunu || tablo.IsCurrentCellInEditMode) return;
        bool izliyor = gosterilen == yayinGunu;
        yayinGunu = g; YayinaVer(); Yaz("Yayındaki akış: " + GunAdi(g));
        if (izliyor) GunAc(g);
    }

    /// <summary>Tablodaki her değişiklikten sonra: kuşakları ve tarihleri düzeltir, motora verir, birazdan kaydedilir.</summary>
    void ListeDegisti()
    {
        if (!hazir) return;
        depo.Ver(gosterilen, liste);
        if (gosterilen == yayinGunu || gosterilen == yayinGunu.AddDays(1)) YayinaVer();
        degisti = true; sonDegisiklik = DateTime.UtcNow;
        EkraniYenile();
    }

    bool Kaydet()
    {
        if (!degisti) return true;
        try { depo.Kaydet(gosterilen); degisti = false; KayitDurumu(); return true; }
        catch (Exception h) when (h is IOException or UnauthorizedAccessException) { sonDegisiklik = DateTime.UtcNow.AddSeconds(10); Yaz("HATA: akış kaydedilemedi, yeniden denenecek: " + h.Message); return false; }
    }

    void KayitDurumu() => sslDosya.Text = GunAdi(gosterilen) + (degisti ? "  (kaydediliyor)" : "  (kaydedildi)");

    void SatirlariEkle(IEnumerable<Oge> yeni, string nereden)
    {
        var l = yeni.ToList();
        liste.RaiseListChangedEvents = false; foreach (var o in l) liste.Add(o);
        liste.RaiseListChangedEvents = true; liste.ResetBindings();
        Yaz($"{l.Count} satır eklendi: {nereden} → {GunAdi(gosterilen)}");
    }

    void dtpGun_ValueChanged(object? sender, EventArgs e) { if (hazir && dtpGun.Value.Date != gosterilen) GunAc(dtpGun.Value); }
    void btnGunOnceki_Click(object? sender, EventArgs e) => GunAc(gosterilen.AddDays(-1));
    void btnGunSonraki_Click(object? sender, EventArgs e) => GunAc(gosterilen.AddDays(1));
    void btnBugun_Click(object? sender, EventArgs e) => GunAc(Bugun);
    void btnYarin_Click(object? sender, EventArgs e) => GunAc(Bugun.AddDays(1));

    void mnuKaydet_Click(object? sender, EventArgs e) { tablo.EndEdit(); if (Kaydet()) Yaz("Kaydedildi: " + GunAdi(gosterilen)); }

    void mnuGunKopyala_Click(object? sender, EventArgs e)
    {
        if (depo.OncekiDolu(gosterilen) is not { } g) { Yaz("Daha önceki günlerde dolu akış yok."); return; }
        SatirlariEkle(depo.Al(g).Select(o => o.Kopya()), GunAdi(g));
    }

    void mnuAc_Click(object? sender, EventArgs e)
    {
        using var d = new OpenFileDialog { Filter = AkisSuzgeci, Title = "Bu güne akış dosyasından ekle" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        try { SatirlariEkle(Liste.Oku(d.FileName), Path.GetFileName(d.FileName)); }
        catch (Exception h) when (h is IOException or JsonException or UnauthorizedAccessException) { Yaz("HATA: dosya okunamadı: " + h.Message); }
    }

    void mnuFarkli_Click(object? sender, EventArgs e)
    {
        tablo.EndEdit();
        using var d = new SaveFileDialog { Filter = AkisSuzgeci, FileName = $"akis_{gosterilen:yyyy-MM-dd}.json" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        try { Liste.Yaz(d.FileName, liste); Yaz("Dosyaya verildi: " + d.FileName); }
        catch (Exception h) when (h is IOException or UnauthorizedAccessException) { Yaz("HATA: dosyaya yazılamadı: " + h.Message); }
    }

    void mnuKlasor_Click(object? sender, EventArgs e) => KlasorAc(depo.Klasor);

    void mnuKontrol_Click(object? sender, EventArgs e)
    {
        foreach (var o in liste) if (o != yayin.Anlik.Oge) o.Kontrol();
        PlanYenile();
        var sorun = new List<string>();
        foreach (var o in liste)
        {
            if (o.Sorun != "") sorun.Add($"{o.Baslik}: {o.Sorun}");
            else if (plan.TryGetValue(o, out var p) && o.Saat != "" && p.Fark > 1) sorun.Add($"{o.Baslik}: {Sure(p.Fark)} geç girecek");
            else if (p.Fark < -1 && yayin.Yedek == null) sorun.Add($"{o.Baslik} öncesinde {Sure(-p.Fark)} boşluk var ve yedek video seçili değil");
        }
        foreach (var s in sorun) Yaz("UYARI: " + s);
        Yaz(sorun.Count == 0 ? $"Kontrol tamam: {liste.Count} satırda sorun yok." : $"Kontrol tamam: {sorun.Count} uyarı.");
        tablo.Invalidate();
    }

    void mnuKayitlar_Click(object? sender, EventArgs e) => KlasorAc(Path.Combine(AppContext.BaseDirectory, "kayit"));

    static void KlasorAc(string k)
    {
        Directory.CreateDirectory(k);
        Process.Start(new ProcessStartInfo(k) { UseShellExecute = true })?.Dispose();
    }

    // ---- Yayın düğmeleri ----

    async void btnBaslat_Click(object? sender, EventArgs e)
    {
        tablo.EndEdit();
        if (Secili is not { } o) return;
        if (gosterilen != yayinGunu && gosterilen != Bugun) { Yaz($"Bu, {GunAdi(gosterilen)} akışı. Yayına yalnızca bugünün akışından satır verilebilir."); return; }
        await Calistir(btnBaslat, () => yayin.Baslat(o));
    }
    async void btnSonraki_Click(object? sender, EventArgs e) => await Calistir(btnSonraki, yayin.Sonraki);
    async void btnSaatli_Click(object? sender, EventArgs e) 
    {
        tablo.EndEdit();
        if (yayin.SaatliSatir() == null)
        {
            bool saatVar = depo.Al(yayinGunu).Any(x => !string.IsNullOrEmpty(x.Saat));
            string neden = saatVar ? "Sabit saatli satırların saati geçmiş ya da videosu sorunlu." : "Bugünün akışında sabit saatli satır yok.";
            Yaz("UYARI: " + neden);
            MessageBox.Show(this, neden + "\n\nBaşlamasını istediğiniz satırın \"Sabit saat\" sütununa çift tıklayıp ileri bir saat yazın (örnek: 20:00), Enter'a basın ve yeniden deneyin.\n\nHemen başlatmak için satırı seçip BAŞLAT'a basın.",
                "Saatli başlat", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }
        await Calistir(btnSaatli, yayin.SaatliBaslat);
    }
    async void btnDurdur_Click(object? sender, EventArgs e) => await Calistir(btnDurdur, yayin.Durdur);
    async void mnuSahneKur_Click(object? sender, EventArgs e) => await Calistir(null, yayin.SahneleriKur);

    protected override bool ProcessCmdKey(ref Message msg, Keys k)
    {
        bool duzenleme = tablo.IsCurrentCellInEditMode;
        switch (k)
        {
            case Keys.F5: btnBaslat.PerformClick(); return true;
            case Keys.F6: btnSonraki.PerformClick(); return true;
            case Keys.F7: btnSaatli.PerformClick(); return true;
            case Keys.F8: btnDurdur.PerformClick(); return true;
            case Keys.Alt | Keys.Up: Tasi(-1); return true;
            case Keys.Alt | Keys.Down: Tasi(1); return true;
            case Keys.Alt | Keys.Shift | Keys.Up: KusagiTasi(-1); return true;
            case Keys.Alt | Keys.Shift | Keys.Down: KusagiTasi(1); return true;
            case Keys.Control | Keys.D: btnKopyala.PerformClick(); return true;
            case Keys.Delete when tablo.Focused && !duzenleme: btnSil.PerformClick(); return true;
        }
        return base.ProcessCmdKey(ref msg, k);
    }

    // ---- Liste düzenleme ----

    async void btnProgramEkle_Click(object? sender, EventArgs e) => await VideoSec(Tur.Program);
    async void btnReklamEkle_Click(object? sender, EventArgs e) => await VideoSec(Tur.Reklam);
    async void btnTanitimEkle_Click(object? sender, EventArgs e) => await VideoSec(Tur.Tanıtım);
    async void btnKusakEkle_Click(object? sender, EventArgs e) => await VideoSec(Tur.Reklam, true);

    void btnCanliEkle_Click(object? sender, EventArgs e)
    {
        var o = new Oge { Baslik = "Canlı yayın", Tur = Tur.Canlı, Sure = 1800 };
        int i = EklemeYeri(false); liste.Insert(i, o); Sec(i);
        Yaz("Canlı satır eklendi. Planlanan süreyi \"Süre\" sütununa yaz (30 = 30 dakika).");
    }

    /// <summary>Seçili satırın altı; kuşağın ortasını bölmemek için gerekirse kuşağın sonu.</summary>
    int EklemeYeri(bool kusagaGirer)
    {
        if (Secili is not { } o || liste.IndexOf(o) is var i && i < 0) return liste.Count;
        return (kusagaGirer ? i : Kusaklar.Aralik(liste, i).Son) + 1;
    }

    void btnYukari_Click(object? sender, EventArgs e) => Tasi(-1);
    void btnAsagi_Click(object? sender, EventArgs e) => Tasi(1);

    void btnKopyala_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } o) return;
        var k = o.Kopya(); k.Saat = "";
        liste.Insert(liste.IndexOf(o) + 1, k); Sec(liste.IndexOf(k));
    }

    void btnSil_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } o) return;
        if (o == yayin.Anlik.Oge) { Yaz("Yayındaki satır silinemez."); return; }
        liste.Remove(o);
    }

    async Task VideoSec(Tur tur, bool yeniKusak = false)
    {
        using var d = new OpenFileDialog { Multiselect = true, Filter = VideoSuzgeci, Title = yeniKusak ? "Kuşağa girecek reklamları seç" : tur + " ekle" };
        if (d.ShowDialog(this) != DialogResult.OK) return;
        bool katilir = !yeniKusak && tur is Tur.Reklam or Tur.Tanıtım && Secili is { Kusak: not "" };
        string kusak = yeniKusak ? Kusaklar.YeniAd(liste) : katilir ? Secili!.Kusak : "";
        await VideoEkle(d.FileNames, tur, EklemeYeri(katilir), kusak);
    }

    async Task VideoEkle(string[] dosyalar, Tur tur, int konum, string kusak)
    {
        var gun = gosterilen;
        foreach (var f in dosyalar)
            try
            {
                bool cevrili = string.Equals(Path.GetDirectoryName(f), Klip.Klasor, StringComparison.OrdinalIgnoreCase)
                    && Path.GetExtension(f).Equals(".avi", StringComparison.OrdinalIgnoreCase);
                if (!cevrili) Yaz("Dönüştürülüyor: " + Path.GetFileName(f));
                var o = new Oge { Baslik = Path.GetFileNameWithoutExtension(f), Dosya = cevrili ? f : await Klip.Cevir(f) };
                if (IsDisposed) return;
                if (gun != gosterilen) { Yaz($"{o.Baslik} eklenmedi: dönüştürülürken başka gün açıldı."); return; }
                o.Tur = tur; o.Kusak = kusak; o.Kontrol();
                konum = Math.Clamp(konum, 0, liste.Count);
                liste.Insert(konum, o); Sec(konum++);
                Yaz("Eklendi: " + o.Baslik);
            }
            catch (Exception h) { Yaz($"HATA: {Path.GetFileName(f)}: {h.Message}"); }
    }

    void Tasi(int yon) { if (Secili is { } o) TasiKonuma(liste.IndexOf(o), liste.IndexOf(o) + yon, false); }

    void KusagiTasi(int yon)
    {
        if (Secili is not { } o) return;
        var (b, s) = Kusaklar.Aralik(liste, liste.IndexOf(o));
        TasiKonuma(liste.IndexOf(o), yon < 0 ? b - 1 : s + 1, true);
    }

    void TasiKonuma(int i, int j, bool kusakla)
    {
        if (i < 0 || j < 0 || j >= liste.Count || i == j) return;
        tablo.EndEdit();
        var (b, s) = kusakla ? Kusaklar.Aralik(liste, i) : (i, i);
        liste.RaiseListChangedEvents = false; int y = Kusaklar.Tasi(liste, b, s, j); liste.RaiseListChangedEvents = true;
        liste.ResetBindings(); Sec(y + i - b);
    }

    // Sağ tık: kuşak ve canlı

    void cmsSatir_Opening(object? sender, CancelEventArgs e)
    {
        if (Secili is not { } o) { e.Cancel = true; return; }
        bool kusakta = o.Kusak != "";
        smiKusakYap.Enabled = !kusakta && Kusaklar.Girebilir(o);
        foreach (var m in new[] { smiKusakYukari, smiKusakAsagi, smiKusakKopyala, smiKusakDagit, smiKusakSil }) m.Enabled = kusakta;
        smiCanliBitir.Enabled = o.Tur == Tur.Canlı; smiCanliBitir.Checked = o.Tur == Tur.Canlı && o.OtomatikBitir;
    }

    void smiKusakYap_Click(object? sender, EventArgs e)
    {
        if (Secili is { } o && Kusaklar.Olustur(liste, liste.IndexOf(o)) is { } ad) { ListeDegisti(); Yaz(ad + " oluşturuldu."); }
    }

    void smiKusakYukari_Click(object? sender, EventArgs e) => KusagiTasi(-1);
    void smiKusakAsagi_Click(object? sender, EventArgs e) => KusagiTasi(1);
    void smiKusakDagit_Click(object? sender, EventArgs e) { if (Secili is { } o) { Kusaklar.Dagit(liste, liste.IndexOf(o)); ListeDegisti(); } }

    void smiKusakKopyala_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } o) return;
        var (b, s) = Kusaklar.Aralik(liste, liste.IndexOf(o)); string ad = Kusaklar.YeniAd(liste);
        var kopya = Enumerable.Range(b, s - b + 1).Select(i => { var k = liste[i].Kopya(); k.Saat = ""; k.Kusak = ad; return k; }).ToList();
        liste.RaiseListChangedEvents = false; for (int i = 0; i < kopya.Count; i++) liste.Insert(s + 1 + i, kopya[i]);
        liste.RaiseListChangedEvents = true; liste.ResetBindings(); Sec(s + 1);
        Yaz($"{ad} eklendi. Kuşak hücresinden tutup istediğin yere sürükleyebilirsin.");
    }

    void smiKusakSil_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } o) return;
        var (b, s) = Kusaklar.Aralik(liste, liste.IndexOf(o));
        if (Enumerable.Range(b, s - b + 1).Any(i => liste[i] == yayin.Anlik.Oge)) { Yaz("Yayındaki kuşak silinemez."); return; }
        if (MessageBox.Show(this, $"{o.Kusak} ({s - b + 1} satır) akıştan silinsin mi?", "Playout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        liste.RaiseListChangedEvents = false; for (int i = s; i >= b; i--) liste.RemoveAt(i);
        liste.RaiseListChangedEvents = true; liste.ResetBindings();
    }

    void smiCanliBitir_Click(object? sender, EventArgs e) { if (Secili is { Tur: Tur.Canlı } o) { o.OtomatikBitir = !o.OtomatikBitir; ListeDegisti(); } }

    void Sec(int i) { if (i >= 0 && i < tablo.Rows.Count) tablo.CurrentCell = tablo.Rows[i].Cells[colBaslik.Index]; }

    // Sürükle-bırak: satır sıralama ve Gezgin'den video ekleme

    void tablo_MouseDown(object? sender, MouseEventArgs e)
    {
        var h = tablo.HitTest(e.X, e.Y); basilan = e.Location;
        if (e.Button == MouseButtons.Right && h.RowIndex >= 0) Sec(h.RowIndex);
        kusakTasi = h.ColumnIndex == colKusak.Index && h.RowIndex >= 0 && liste[h.RowIndex].Kusak != "";
        bool tutulur = kusakTasi || h.ColumnIndex == colNo.Index || h.ColumnIndex == colGiris.Index || h.ColumnIndex == colBaslik.Index;
        tasinan = e.Button == MouseButtons.Left && tutulur && !tablo.IsCurrentCellInEditMode ? h.RowIndex : -1;
    }

    void tablo_MouseMove(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left || tasinan < 0 || tasinan >= liste.Count || Math.Abs(e.Y - basilan.Y) < 8) return;
        tablo.DoDragDrop(liste[tasinan], DragDropEffects.Move); tasinan = -1;
    }

    void tablo_DragOver(object? sender, DragEventArgs e)
        => e.Effect = e.Data!.GetDataPresent(typeof(Oge)) ? DragDropEffects.Move : e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;

    async void tablo_DragDrop(object? sender, DragEventArgs e)
    {
        var p = tablo.PointToClient(new Point(e.X, e.Y)); int satir = tablo.HitTest(p.X, p.Y).RowIndex;
        if (e.Data!.GetData(typeof(Oge)) is Oge o) TasiKonuma(liste.IndexOf(o), satir < 0 ? liste.Count - 1 : satir, kusakTasi);
        else if (e.Data.GetData(DataFormats.FileDrop) is string[] f) await VideoEkle(f, Tur.Program, satir < 0 ? liste.Count : Kusaklar.Aralik(liste, satir).Bas, "");
    }

    // ---- Tablo ----

    void tablo_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= liste.Count) return;
        var o = liste[e.RowIndex]; var a = yayin.Anlik; var s = e.CellStyle!;
        bool yayinda = o == a.Oge && a.Durum == Durum.Yayinda;
        if (yayinda) { s.BackColor = Color.FromArgb(28, 88, 56); s.SelectionBackColor = Color.FromArgb(36, 112, 72); }
        else if (o.Sorun != "") s.ForeColor = Color.FromArgb(255, 120, 110);
        else if (o.Oynandi && a.Durum != Durum.Kapali) s.ForeColor = Color.FromArgb(120, 125, 135);
        plan.TryGetValue(o, out var p);

        if (e.ColumnIndex == colNo.Index) Ver(e, yayinda ? "▶" : o.Sorun != "" ? "!" : o.Oynandi && a.Durum != Durum.Kapali ? "✓" : (e.RowIndex + 1).ToString());
        else if (e.ColumnIndex == colTur.Index && !yayinda) s.ForeColor = o.Tur switch { Tur.Reklam => Color.FromArgb(245, 185, 90), Tur.Tanıtım => Color.FromArgb(130, 180, 250), Tur.Canlı => Color.FromArgb(255, 110, 100), _ => s.ForeColor };
        else if (e.ColumnIndex == colSure.Index) Ver(e, Sure(o.Sure));
        else if (e.ColumnIndex == colKusak.Index)
        {
            if (!yayinda) s.ForeColor = Color.FromArgb(245, 185, 90);
            if (o.Kusak == "") { Ver(e, ""); return; }
            var (b, son) = Kusaklar.Aralik(liste, e.RowIndex);
            Ver(e, e.RowIndex == b ? $"{o.Kusak} · {Sure(Enumerable.Range(b, son - b + 1).Sum(i => liste[i].Sure))}" : e.RowIndex == son ? "   └" : "   │");
        }
        else if (e.ColumnIndex == colUyari.Index && o.Sorun == "" && o.Tur == Tur.Canlı) { if (!yayinda) s.ForeColor = Color.FromArgb(150, 156, 168); Ver(e, o.OtomatikBitir ? "süre dolunca biter" : "elle bitirilir"); }
        else if (e.ColumnIndex == colGiris.Index) Ver(e, yayinda ? "YAYINDA" : p.Giris?.ToString("HH:mm:ss") ?? "");
        else if (e.ColumnIndex == colFark.Index)
        {
            if (yayinda || o.Saat == "" || p.Giris == null) Ver(e, "");
            else if (Math.Abs(p.Fark) <= 1) { s.ForeColor = Color.FromArgb(110, 210, 140); Ver(e, "tam"); }
            else if (p.Fark > 0) { s.ForeColor = Color.FromArgb(255, 120, 110); Ver(e, "+" + Sure(p.Fark)); }
            else { s.ForeColor = Color.FromArgb(245, 185, 90); Ver(e, "-" + Sure(-p.Fark)); }
        }
    }

    static void Ver(DataGridViewCellFormattingEventArgs e, string deger) { e.Value = deger; e.FormattingApplied = true; }

    /// <summary>Yazılan saati 20:00:00 biçimine çevirir; geçersizse eski değer kalır.</summary>
    void tablo_CellParsing(object? sender, DataGridViewCellParsingEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= liste.Count) return;
        if (e.ColumnIndex == colSure.Index)
        {
            if (Planlayici.SureOku(e.Value?.ToString(), out double sn)) e.Value = sn;
            else { Yaz($"\"{e.Value}\" süre değil. Örnek: 30 (dakika), 45:00 ya da 1:30:00"); e.Value = liste[e.RowIndex].Sure; }
            e.ParsingApplied = true; return;
        }
        if (e.ColumnIndex != colSaat.Index) return;
        string m = e.Value?.ToString()?.Trim() ?? "";
        if (m == "") e.Value = "";
        else if (Planlayici.SaatOku(m, out var t)) e.Value = t.ToString(@"hh\:mm\:ss");
        else { e.Value = liste[e.RowIndex].Saat; Yaz($"\"{m}\" saat değil. Örnek: 20:00 ya da 20:00:30"); }
        e.ParsingApplied = true;
    }

    void tablo_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (!hazir || e.RowIndex < 0 || e.RowIndex >= liste.Count) return;
        var o = liste[e.RowIndex];
        if (e.ColumnIndex == colTur.Index || e.ColumnIndex == colSure.Index) o.Kontrol();
        ListeDegisti();
        if (e.ColumnIndex == colSaat.Index) SaatBildir(o);
    }

    void tablo_CellBeginEdit(object? sender, DataGridViewCellCancelEventArgs e)
    {
        if (e.RowIndex >= liste.Count) return;
        var o = liste[e.RowIndex];
        if (e.ColumnIndex == colSure.Index && o.Tur != Tur.Canlı) e.Cancel = true;       // videonun süresi dosyadan gelir
        else if ((e.ColumnIndex == colSure.Index || e.ColumnIndex == colTur.Index) && o == yayin.Anlik.Oge) { e.Cancel = true; Yaz("Yayındaki satırın türü ve süresi değiştirilemez."); }
    }

    /// <summary>Saat yazılınca ne olacağını hemen söyler.</summary>
    void SaatBildir(Oge o)
    {
        if (Planlayici.SaateKalan(o, Simdi) is not { } kalan) return;
        if (kalan <= 0) Yaz($"UYARI: {o.Saat} geçti, \"{o.Baslik}\" o saatte başlamaz.");
        else if (yayin.Anlik.Durum == Durum.Kapali && kalan < 86400) Yaz(yayin.Otomatik ? $"{o.Baslik} saat {o.Saat} olunca kendiliğinden başlayacak ({Sure(kalan)} sonra)."
            : "Otomatik başlatma kapalı: sağdaki seçeneği açın ya da SAATLİ BAŞLAT'a basın.");
    }

    void tablo_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (tablo.CurrentCell is DataGridViewCheckBoxCell or DataGridViewComboBoxCell) tablo.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    void tablo_DataError(object? sender, DataGridViewDataErrorEventArgs e) => e.ThrowException = false;

    async void tablo_CurrentCellChanged(object? sender, EventArgs e)
    {
        var o = Secili;
        lblSecili.Text = o == null ? "—" : $"{o.Baslik}  ·  {Sure(o.Sure)}";
        if (o == null || o.Sorun != "") { picOnizleme.Image = null; return; }
        if (!kareler.TryGetValue(o.Dosya, out var kare))
        {
            picOnizleme.Image = null; kareler[o.Dosya] = null;
            try { kare = await Klip.Kare(o.Dosya, Math.Min(3, o.Sure / 2)); } catch (Exception h) { Yaz("Önizleme alınamadı: " + h.Message); }
            kareler[o.Dosya] = kare;
        }
        if (!IsDisposed && Secili == o) picOnizleme.Image = kare;
    }

    // ---- Sağ panel ----

    void YedekAyarla(string yol)
    {
        var o = yol == "" ? null : new Oge { Baslik = Path.GetFileNameWithoutExtension(yol), Dosya = yol, Tur = Tur.Tanıtım };
        o?.Kontrol();
        yayin.Yedek = o is { Sorun: "" } ? o : null; ayar.Yedek = yol;
        lblYedek.Text = o == null ? "Seçilmedi: boşlukta ekran siyah kalır" : o.Sorun != "" ? $"{o.Baslik}: {o.Sorun}" : $"{o.Baslik}  ·  {Sure(o.Sure)}\nBoşlukta ve liste bitince döner";
    }

    void btnYedekSec_Click(object? sender, EventArgs e)
    {
        if (Secili is not { } o) return;
        if (o.Sorun != "") { Yaz($"Yedek yapılamaz: {o.Baslik}: {o.Sorun}"); return; }
        YedekAyarla(o.Dosya); Yaz("Yedek video: " + o.Baslik);
    }

    void btnYedekSil_Click(object? sender, EventArgs e) => YedekAyarla("");
    void chkBasaDon_CheckedChanged(object? sender, EventArgs e) => yayin.Dongu = ayar.BasaDon = chkBasaDon.Checked;
    void chkSaatindeKes_CheckedChanged(object? sender, EventArgs e) => yayin.SaatindeKes = ayar.SaatindeKes = chkSaatindeKes.Checked;

    void chkOtomatik_CheckedChanged(object? sender, EventArgs e) => yayin.Otomatik = ayar.Otomatik = chkOtomatik.Checked;

    // ---- Ekran ----

    void tmrEkran_Tick(object? sender, EventArgs e)
    {
        var a = yayin.Anlik; var an = Simdi;
        // Yayında ya da yedekte videonun kalanı, beklerken başlayacak satıra kalan süre
        double? saate = a.Oge == null && a.Siradaki is { } b ? Planlayici.SaateKalan(b, an) : null;
        lblKalan.Text = a.Oge != null ? Sure(a.Kalan, true) : saate is { } sn ? Sure(sn, sn < 3600) : "--:--.-";
        kapKalan.Text = saate != null ? "BAŞLAMASINA" : "KALAN";
        lblKalan.ForeColor = a.Durum == Durum.Yayinda && a.Kalan < 10 ? Color.FromArgb(255, 110, 100) : Color.Gold;
        prgIlerleme.Value = a.Oge is { Sure: > 0 } o ? (int)Math.Clamp(1000 * (1 - a.Kalan / o.Sure), 0, 1000) : 0;
        if (degisti && !tablo.IsCurrentCellInEditMode && DateTime.UtcNow - sonDegisiklik > TimeSpan.FromSeconds(1)) Kaydet();
        if (a.Asim > 0) { lblKalan.Text = "+" + Sure(a.Asim, a.Asim < 3600); kapKalan.Text = "SÜRE AŞIMI"; }
        else if (a.Durum == Durum.Yayinda && a.Oge?.Tur == Tur.Canlı) kapKalan.Text = "PLANA GÖRE KALAN";
        if (an.Second != sonSaniye) { sonSaniye = an.Second; EkraniYenile(); }
    }

    void EkraniYenile()
    {
        var a = yayin.Anlik; var an = Simdi;
        GunDegistiMi();
        lblSaat.Text = an.ToString("HH:mm:ss");
        bool kopuk = a.Durum != Durum.Kapali && !a.VizBagli;
        (lblDurum.Text, lblDurum.BackColor) = kopuk ? ("VİZ KOPTU", Turuncu) : a.Durum is Durum.Yayinda or Durum.Yedekte && !a.Ekranda ? ("VİDEO\nALTTA", Turuncu) : a.Durum switch
        {
            Durum.Yayinda => (a.Oge?.Tur == Tur.Canlı ? "CANLI" : "YAYINDA", Kirmizi), Durum.Yedekte => ("YEDEK", Turuncu), Durum.Bekliyor => ("BEKLİYOR", Turuncu),
            _ when a.Siradaki != null => ("SAATİ\nBEKLİYOR", Mavi), _ => ("KAPALI", Gri)
        };
        PlanYenile();
        lblSimdi.Text = a.Oge?.Baslik ?? "—";
        btnSonraki.Text = a.Durum == Durum.Yayinda && a.Oge?.Tur == Tur.Canlı ? "CANLIYI BİTİR" : "⏭ SONRAKİ";
        kapSimdi.Text = "ŞİMDİ" + KusakDurumu(a);
        lblGun.Text = GunAdi(gosterilen) + "  ·  " + (gosterilen == Bugun ? "BUGÜN" : gosterilen == Bugun.AddDays(1) ? "YARIN" : gosterilen < Bugun ? "GEÇMİŞ GÜN" : "İLERİ TARİH")
            + (gosterilen == yayinGunu ? "  ·  yayındaki akış" : gosterilen == yayinGunu.AddDays(1) ? "  ·  sıradaki akış, gün bitince kendiliğinden geçilir" : "");
        lblGun.ForeColor = gosterilen == yayinGunu ? Color.FromArgb(110, 210, 140) : Color.FromArgb(245, 185, 90);
        KayitDurumu();
        Text = $"{GunAdi(gosterilen)} - Playout (yalnızca bu bilgisayardaki Viz)";
        lblSiradaki.Text = a.Siradaki is not { } s ? a.Durum == Durum.Kapali ? "—" : yayin.Yedek != null ? "Liste sonu, sonra yedek" : "Liste sonu"
            : plan.TryGetValue(s, out var p) && p.Giris is { } g ? $"{g:HH:mm:ss}  {s.Baslik}" : s.Baslik;
        sslViz.Text = a.VizBagli ? "● Viz bağlı" : "● Viz bağlı değil"; sslViz.ForeColor = a.VizBagli ? Color.FromArgb(110, 210, 140) : Color.FromArgb(255, 120, 110);
        tablo.Invalidate();
    }

    /// <summary>Yayındaki kuşağın kaçıncı satırında olunduğu ve kuşağın bitmesine kalan süre.</summary>
    string KusakDurumu(Anlik a)
    {
        if (a.Durum != Durum.Yayinda || a.Oge is not { Kusak: not "" } o) return "";
        var l = depo.Al(o.AkisGunu); int i = l.IndexOf(o); if (i < 0) return "";
        var (b, s) = Kusaklar.Aralik(l, i);
        return $"  ·  {o.Kusak}  {i - b + 1}/{s - b + 1}  ·  kuşağın bitmesine {Sure(a.Kalan + l.Skip(i + 1).Take(s - i).Sum(x => x.Sure))}";
    }

    void PlanYenile()
    {
        var akis = depo.Al(yayinGunu).Concat(depo.Al(yayinGunu.AddDays(1))).ToList();
        var a = yayin.Anlik; var an = Simdi;
        plan = a.Durum switch
        {
            Durum.Yayinda when a.Oge != null => Planlayici.Hesapla(akis.Skip(akis.IndexOf(a.Oge) + 1), an.AddSeconds(a.Kalan), yayin.SaatindeKes),
            Durum.Yedekte or Durum.Bekliyor when a.Siradaki != null => Planlayici.Hesapla(akis.Skip(Math.Max(0, akis.IndexOf(a.Siradaki))), an, yayin.SaatindeKes),
            Durum.Kapali => Planlayici.Hesapla(akis, null, yayin.SaatindeKes),
            _ => new()
        };
        if (gosterilen != yayinGunu && gosterilen != yayinGunu.AddDays(1))
            foreach (var (o, p) in Planlayici.Hesapla(liste, null, yayin.SaatindeKes)) plan[o] = p;
        double T(Tur t) => liste.Where(x => x.Tur == t && x.Sorun == "").Sum(x => x.Sure);
        double reklam = T(Tur.Reklam), toplam = reklam + T(Tur.Program) + T(Tur.Tanıtım) + T(Tur.Canlı);
        var son = liste.LastOrDefault(x => plan.TryGetValue(x, out var p) && p.Giris != null);
        lblOzet.Text = $"Toplam: {Sure(toplam)}  ({liste.Count} satır)\nReklam: {Sure(reklam)}" + (toplam > 0 ? $"  (%{100 * reklam / toplam:0})" : "")
            + $"\nBitiş: {(son == null ? "—" : plan[son].Giris!.Value.AddSeconds(son.Sure).ToString("HH:mm:ss"))}\nSorunlu satır: {liste.Count(x => x.Sorun != "")}";
    }

    static string Sure(double sn, bool onda = false)
    {
        var t = TimeSpan.FromSeconds(Math.Max(0, onda ? sn : Math.Round(sn)));
        if (t.TotalHours >= 1) return $"{(int)t.TotalHours}:{t:mm\\:ss}";
        return t.ToString(onda ? @"mm\:ss\.f" : @"mm\:ss");
    }

    // ---- Yardımcılar ----

    Oge? Secili => tablo.CurrentRow?.DataBoundItem as Oge;

    void Ui(Action a) { if (IsHandleCreated && !IsDisposed && !Disposing) BeginInvoke(a); }

    void Yaz(string m)
    {
        lstKayit.Items.Insert(0, $"{DateTime.Now:HH:mm:ss}  {m}");
        while (lstKayit.Items.Count > 300) lstKayit.Items.RemoveAt(300);
    }

    async Task Calistir(Button? dugme, Action a)
    {
        if (dugme != null) dugme.Enabled = false;
        // Hata iş parçacığının içinde yakalanır; yoksa Visual Studio hata ayıklarken burada durur
        var hata = await Task.Run(() => { try { a(); return null; } catch (Exception h) { return h.GetBaseException(); } });
        if (hata != null) Yaz("HATA: " + hata.Message);
        if (dugme != null) dugme.Enabled = true;
    }
}
