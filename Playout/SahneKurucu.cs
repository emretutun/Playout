using System.Globalization;
namespace Playout;

/// <summary>Playout'un video sahnesini kurar. Var olan sahnenin ustune yazmaz, ekrandaki katmanlara dokunmaz.</summary>
public sealed class SahneKurucu(VizBaglanti viz)
{
    readonly Dictionary<string, string> sonKok = new();

    /// <summary>Sahne yoksa /000_WORK altina kurar; ne yaptigini dondurur.</summary>
    public string EksikseKur()
    {
        OnAir();
        if (V($"SCENE EXIST {Yayin.Video}") != "0") return "Zaten var, dokunulmadı: " + Yayin.Video;
        string s = VideoSahnesi();
        V($"SCENE SAVE_TO_DATABASE {s["SCENE*".Length..]} {Yayin.Video}");
        if (V($"SCENE EXIST {Yayin.Video}") == "0") throw new InvalidOperationException("Sahne kaydedilemedi: " + Yayin.Video);
        return "Kuruldu: " + Yayin.Video;
    }

    string V(string k) => viz.Gonder(k);
    static string S(double d) => d.ToString("0.###", CultureInfo.InvariantCulture);
    void OnAir() { if (V("MAIN IS_ON_AIR") != "1") { V("MAIN SWITCH_EXTERNAL"); Thread.Sleep(1500); } }

    string Yeni()
    {
        string s = V("SCENE NEW");
        return s.StartsWith("SCENE*#") ? s : throw new InvalidOperationException("Sahne açılamadı: " + s);
    }

    string Ekle(string s, string ad)
    {
        string p = sonKok.TryGetValue(s, out var son) ? V($"{s}*TREE*{son} ADD NEXT") : V($"{s}*TREE ADD TOP");
        string yol = "/" + p.Split(' ')[0].TrimStart('/');
        V($"{s}*TREE*{yol}*NAME SET {ad}");
        sonKok[s] = yol;
        return $"{s}*TREE*${ad}";
    }

    void Kutu(string k, double en, double boy)
    {
        V($"{k}*GEOM SET BUILT_IN*GEOM*Rectangle"); V($"{k}*GEOM*width SET {S(en)}"); V($"{k}*GEOM*height SET {S(boy)}");
    }

    string VideoSahnesi()
    {
        string s = Yeni();
        foreach (var ad in new[] { "VIDEO_A", "VIDEO_B" })
        {
            string k = Ekle(s, ad), f = k + "*FUNCTION*SoftClip";
            Kutu(k, 736.4, 414.2);                    // kameranin gordugu alanin tamami
            V($"{k}*FUNCTION SET BUILT_IN*FUNCTION*SoftClip");
            V($"{f}*auto_scale SET 1"); V($"{f}*force_opaque SET 1"); V($"{f}*loop SET 0");
            V($"{k}*TEXTURE*MAPPING SET VERTEX"); V($"{k}*ACTIVE SET 0");
        }
        return s;
    }
}
