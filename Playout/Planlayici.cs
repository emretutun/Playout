using System.Globalization;
namespace Playout;

/// <summary>Saat hesaplari ve akisin tahmini zaman cizelgesi. Viz'den ve arayuzden bagimsizdir.</summary>
public static class Planlayici
{
    static readonly string[] Bicimler = { @"h\:m", @"h\:m\:s", @"hh\:mm", @"hh\:mm\:ss" };

    /// <summary>"20:00", "20.00" ya da "20:00:30" kabul eder.</summary>
    public static bool SaatOku(string? metin, out TimeSpan saat)
        => TimeSpan.TryParseExact((metin ?? "").Trim().Replace('.', ':'), Bicimler, CultureInfo.InvariantCulture, out saat) && saat < TimeSpan.FromDays(1);

    /// <summary>Canli satirin suresi: "30" = 30 dakika, "30:00" = 30 dakika, "1:30:00" = bir bucuk saat.</summary>
    public static bool SureOku(string? metin, out double saniye)
    {
        saniye = 0;
        var p = (metin ?? "").Trim().Replace('.', ':').Split(':');
        if (p.Length > 3) return false;
        foreach (var s in p)
        {
            if (!int.TryParse(s, NumberStyles.None, CultureInfo.InvariantCulture, out int n) || n > 999) return false;
            saniye = saniye * 60 + n;
        }
        if (p.Length == 1) saniye *= 60;
        return saniye is >= 1 and < 86400;
    }

    /// <summary>Saatin 'an'a en yakin gunku karsiligi; satirin tarihi bilinmiyorsa kullanilir.</summary>
    public static DateTime EnYakin(TimeSpan saat, DateTime an)
    {
        var t = an.Date + saat;
        if (t - an > TimeSpan.FromHours(12)) t = t.AddDays(-1);
        else if (an - t >= TimeSpan.FromHours(12)) t = t.AddDays(1);
        return t;
    }

    /// <summary>
    /// Bir gunun satirlarina tarih verir. Sabit saat bir oncekinden 12 saatten cok geriye dusuyorsa (23:30'dan sonra 00:30)
    /// gece yarisi gecilmis demektir. Bastaki saatsiz satirlar gun baslamadan yayina girmez.
    /// </summary>
    public static void TarihVer(IEnumerable<Oge> satirlar, DateTime gun)
    {
        TimeSpan? onceki = null; int ek = 0;
        foreach (var o in satirlar)
        {
            o.AkisGunu = gun; o.GunBasi = null;
            if (SaatOku(o.Saat, out var s))
            {
                if (onceki is { } p && p - s > TimeSpan.FromHours(12)) ek++;
                onceki = s;
            }
            else if (onceki == null) o.GunBasi = gun;
            o.Tarih = gun.AddDays(ek);
        }
    }

    static DateTime? Hedef(Oge o, DateTime an)
        => SaatOku(o.Saat, out var s) ? (o.Tarih is { } t ? t + s : EnYakin(s, an)) : o.GunBasi > an ? o.GunBasi : null;

    /// <summary>Satirin baslayacagi ana kalan saniye (gectiyse eksi). Beklenecek bir saat yoksa null.</summary>
    public static double? SaateKalan(Oge o, DateTime an) => (Hedef(o, an) - an)?.TotalSeconds;

    /// <param name="Fark">Arti: gecikme, eksi: onceki satirdan sonra bosluk (saniye).</param>
    public readonly record struct Satir(DateTime? Giris, double Fark);

    /// <summary>Oynatilmamis satirlarin tahmini girisleri. an: sonraki satirin en erken baslayabilecegi an; null ise ilk sabit saatten baslar.</summary>
    public static Dictionary<Oge, Satir> Hesapla(IEnumerable<Oge> sonrakiler, DateTime? an, bool saatindeKes)
    {
        var sonuc = new Dictionary<Oge, Satir>();
        foreach (var o in sonrakiler)
        {
            if (o.Sorun != "") { sonuc[o] = new(null, 0); continue; }
            double fark = 0;
            if ((an != null || o.Saat != "") && Hedef(o, an ?? DateTime.Now) is { } hedef)
            {
                if (an is { } a) fark = (a - hedef).TotalSeconds;
                if (an == null || fark < 0 || saatindeKes) an = hedef;
            }
            sonuc[o] = new(an, fark);
            an = an?.AddSeconds(o.Sure);
        }
        return sonuc;
    }
}
