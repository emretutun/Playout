using System.Globalization;
namespace Playout;

/// <summary>Gunluk akislar: her gun icin klasorde ayri bir dosya (2026-12-22.json). Okunan gun bellekte kalir, satirlarin kimligi degismez.</summary>
public sealed class AkisDeposu(string klasor)
{
    readonly Dictionary<DateTime, List<Oge>> gunler = new();
    public string Klasor => klasor;

    string Yol(DateTime gun) => Path.Combine(klasor, gun.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".json");

    public bool Bos => !Directory.Exists(klasor) || !Directory.EnumerateFiles(klasor, "????-??-??.json").Any();

    public List<Oge> Al(DateTime gun)
    {
        gun = gun.Date;
        if (gunler.TryGetValue(gun, out var l)) return l;
        l = File.Exists(Yol(gun)) ? Liste.Oku(Yol(gun)) : new();
        Planlayici.TarihVer(l, gun);
        return gunler[gun] = l;
    }

    public void Ver(DateTime gun, IEnumerable<Oge> satirlar)
    {
        var l = satirlar.ToList(); Kusaklar.Duzelt(l); Planlayici.TarihVer(l, gun.Date); gunler[gun.Date] = l;
    }

    public void Kaydet(DateTime gun)
    {
        var l = Al(gun);
        if (l.Count == 0 && !File.Exists(Yol(gun))) return;
        Directory.CreateDirectory(klasor); Liste.Yaz(Yol(gun), l);
    }

    /// <summary>Bu gunden onceki, bos olmayan en yakin akisin gunu.</summary>
    public DateTime? OncekiDolu(DateTime gun)
    {
        if (!Directory.Exists(klasor)) return null;
        var tarihler = new List<DateTime>();
        foreach (var f in Directory.EnumerateFiles(klasor, "????-??-??.json"))
            if (DateTime.TryParseExact(Path.GetFileNameWithoutExtension(f), "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t) && t < gun.Date) tarihler.Add(t);
        foreach (var t in tarihler.OrderDescending()) if (Al(t).Count > 0) return t;
        return null;
    }
}
