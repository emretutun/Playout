using System.Diagnostics;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
namespace Playout;

public enum Tur { Program, Reklam, Tanıtım, Canlı }

/// <summary>Akistaki bir satir.</summary>
public sealed class Oge
{
    public string Baslik { get; set; } = "";
    public string Dosya { get; set; } = "";
    public double Sure { get; set; }
    public Tur? Tur { get; set; } = Playout.Tur.Program;
    /// <summary>Sabit baslangic saati, "20:00:00"; bos ise onceki satir bitince baslar.</summary>
    public string Saat { get; set; } = "";
    /// <summary>Yalnizca eski listeleri okumak icin: orada logosuz satir reklam ya da tanitimdir.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] public bool? Logo { get; set; }

    /// <summary>Reklam kusaginin adi; bos ise satir kusakta degildir.</summary>
    public string Kusak { get; set; } = "";
    /// <summary>Canli satir planlanan suresi dolunca kendiliginden bitsin; kapaliysa operator bitirir.</summary>
    public bool OtomatikBitir { get; set; }

    // Planlayici.TarihVer doldurur
    [JsonIgnore] public DateTime AkisGunu { get; set; }     // hangi gunun akisinda
    [JsonIgnore] public DateTime? Tarih { get; set; }       // sabit saatin tarihi (gece yarisindan sonrasi ertesi gun)
    [JsonIgnore] public DateTime? GunBasi { get; set; }     // gunun basindaki saatsiz satirlar bundan once girmez

    [JsonIgnore] public string Sorun { get; set; } = "";
    [JsonIgnore] public bool Oynandi { get; set; }

    public Oge Kopya() => (Oge)MemberwiseClone();

    /// <summary>Dosyayi yoklar; sureyi ve Sorun alanini gunceller.</summary>
    public void Kontrol()
    {
        if (Tur == Playout.Tur.Canlı) { Sorun = Sure >= 1 ? "" : "Süre girin"; return; }
        try { Sorun = ""; if (!File.Exists(Dosya)) Sorun = "Dosya yok"; else { Sure = Klip.SureOku(Dosya); if (Sure < 1) Sorun = "Video çok kısa"; } }
        catch (Exception e) when (e is IOException or InvalidDataException or UnauthorizedAccessException) { Sorun = "Video okunamadı"; }
    }
}

public static class Klip
{
    public const string Klasor = @"C:\ProgramData\vizrt\Viz3\clip\PLAYOUT_TEST";

    /// <summary>AVI basligindan sure (saniye).</summary>
    public static double SureOku(string yol)
    {
        using var r = new BinaryReader(File.OpenRead(yol));
        byte[] b = r.ReadBytes(65536);
        if (b.Length < 56 || Encoding.ASCII.GetString(b, 0, 4) != "RIFF" || Encoding.ASCII.GetString(b, 24, 4) != "avih")
            throw new InvalidDataException("AVI degil: " + yol);
        uint kare = BitConverter.ToUInt32(b, 48);
        int d = b.AsSpan().IndexOf("dmlh"u8);            // 1 GB ustu AVI: avih yalnizca ilk parcayi sayar, toplam dmlh'dedir
        if (d > 0 && d + 12 <= b.Length) kare = Math.Max(kare, BitConverter.ToUInt32(b, d + 8));
        return BitConverter.ToUInt32(b, 32) / 1e6 * kare;
    }

    /// <summary>Videodan onizleme karesi.</summary>
    public static async Task<System.Drawing.Image?> Kare(string yol, double sn)
    {
        var p = new ProcessStartInfo("ffmpeg") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardOutput = true };
        foreach (var a in new[] { "-nostdin", "-v", "quiet", "-ss", sn.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture), "-i", yol, "-frames:v", "1", "-vf", "scale=512:288", "-f", "image2pipe", "-c:v", "png", "-" }) p.ArgumentList.Add(a);
        using var islem = Process.Start(p)!; using var ms = new MemoryStream();
        await islem.StandardOutput.BaseStream.CopyToAsync(ms); await islem.WaitForExitAsync();
        if (ms.Length == 0) return null;
        ms.Position = 0; using var gecici = System.Drawing.Image.FromStream(ms);
        return new System.Drawing.Bitmap(gecici);
    }

    /// <summary>Canli satirda, kamera girisi olmayan bilgisayarda donen temsili goruntu. Yoksa bir kez uretilir.</summary>
    public static async Task<string> CanliTemsili()
    {
        string hedef = Path.Combine(Klasor, "_canli_temsili.avi"), gecici = Path.Combine(Klasor, "_canli_temsili.tmp.avi");
        if (File.Exists(hedef)) return hedef;
        Directory.CreateDirectory(Klasor);
        await Ffmpeg("-nostdin", "-v", "error", "-y", "-f", "lavfi", "-i", "color=c=0x14233c:s=1024x576:r=25:d=20", "-f", "lavfi", "-i", "color=c=0xc82832:s=200x8:r=25:d=20",
            "-filter_complex", @"[0][1]overlay=x='mod(t*122.4,1224)-200':y=360,drawtext=fontfile='C\:/Windows/Fonts/arialbd.ttf':text='CANLI YAYIN':fontsize=88:fontcolor=white:x=(w-tw)/2:y=230,scale=720:576,setsar=64/45",
            "-c:v", "dvvideo", "-pix_fmt", "yuv420p", "-vtag", "dvsd", gecici);
        File.Move(gecici, hedef, true);
        return hedef;
    }

    static async Task Ffmpeg(params string[] arg)
    {
        var p = new ProcessStartInfo("ffmpeg") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardError = true };
        foreach (var a in arg) p.ArgumentList.Add(a);
        using var islem = Process.Start(p)!;
        string hata = await islem.StandardError.ReadToEndAsync(); await islem.WaitForExitAsync();
        if (islem.ExitCode != 0) throw new InvalidOperationException("ffmpeg: " + hata);
    }

    /// <summary>Herhangi bir videoyu SoftClip'in oynatabildigi DV AVI'ye cevirir (sessiz, 25 kare).</summary>
    public static async Task<string> Cevir(string kaynak)
    {
        Directory.CreateDirectory(Klasor);
        string ad = string.Concat(Path.GetFileNameWithoutExtension(kaynak).Select(c => char.IsAsciiLetterOrDigit(c) || c is '_' or '-' ? c : '_'));
        string hedef = Path.Combine(Klasor, ad + ".avi");
        for (int i = 2; File.Exists(hedef); i++) hedef = Path.Combine(Klasor, $"{ad}_{i}.avi");
        try
        {
            await Ffmpeg("-nostdin", "-v", "error", "-n", "-i", kaynak, "-map", "0:v:0", "-an", "-vf",
            "scale=1024:576:force_original_aspect_ratio=decrease,pad=1024:576:(ow-iw)/2:(oh-ih)/2,scale=720:576,setsar=64/45",
            "-r", "25", "-c:v", "dvvideo", "-pix_fmt", "yuv420p", "-vtag", "dvsd", hedef);
        }
        catch (InvalidOperationException) { try { File.Delete(hedef); } catch (IOException) { } throw; }
        return hedef;
    }
}

public static class Liste
{
    static readonly JsonSerializerOptions Ayar = new()
    {
        WriteIndented = true, Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        Converters = { new JsonStringEnumConverter() }
    };

    public static List<Oge> Oku(string yol)
    {
        string metin = File.ReadAllText(yol);
        var l = JsonSerializer.Deserialize<List<Oge>>(metin, Ayar) ?? new();
        bool eski = !metin.Contains("\"Tur\"");       // onceki surumun listesi: turu logodan cikar
        foreach (var o in l)
        {
            if (eski && o.Logo == false) o.Tur = o.Baslik.Contains("Tanıtım", StringComparison.OrdinalIgnoreCase) ? Tur.Tanıtım : Tur.Reklam;
            o.Tur ??= Tur.Program; o.Logo = null;
            o.Kontrol();
        }
        return l;
    }

    public static void Yaz(string yol, IEnumerable<Oge> l) => DosyaYaz(yol, l.ToList());

    /// <summary>Once gecici dosyaya yazar; yarida kesilirse eski dosya bozulmaz.</summary>
    internal static void DosyaYaz<T>(string yol, T nesne)
    {
        string gecici = yol + ".tmp";
        File.WriteAllText(gecici, JsonSerializer.Serialize(nesne, Ayar));
        File.Move(gecici, yol, true);
    }
}

/// <summary>Uygulama ayarlari (ayar.json).</summary>
public sealed class Ayarlar
{
    public string SonAkis { get; set; } = "";
    public string? Yedek { get; set; }
    public bool BasaDon { get; set; }
    public bool SaatindeKes { get; set; }
    public bool Otomatik { get; set; } = true;

    static string Yol => Path.Combine(AppContext.BaseDirectory, "ayar.json");
    public static Ayarlar Oku()
    {
        try { return File.Exists(Yol) ? JsonSerializer.Deserialize<Ayarlar>(File.ReadAllText(Yol)) ?? new() : new(); }
        catch (Exception e) when (e is JsonException or IOException) { return new(); }
    }
    public void Yaz() => Liste.DosyaYaz(Yol, this);
}
