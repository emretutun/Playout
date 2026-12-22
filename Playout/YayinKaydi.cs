using System.Globalization;
using System.Text;
namespace Playout;

/// <summary>Neyin saat kacta, kac saniye yayinlandigini gunluk CSV dosyasina yazar (Excel ile acilir).</summary>
public sealed class YayinKaydi(string klasor)
{
    public string Klasor => klasor;

    public void Ekle(DateTime baslangic, Oge o, double oynayan, string sonuc)
    {
        Directory.CreateDirectory(klasor);
        string yol = Path.Combine(klasor, baslangic.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ".csv");
        var b = new StringBuilder();
        if (!File.Exists(yol)) b.AppendLine("Başlangıç;Bitiş;Tür;Başlık;Süre (sn);Oynayan (sn);Sonuç");
        string S(double d) => d.ToString("0.0", CultureInfo.GetCultureInfo("tr-TR"));
        b.AppendLine(string.Join(';', baslangic.ToString("HH:mm:ss"), baslangic.AddSeconds(oynayan).ToString("HH:mm:ss"), o.Tur, "\"" + o.Baslik.Replace("\"", "\"\"") + "\"", S(o.Sure), S(oynayan), sonuc));
        File.AppendAllText(yol, b.ToString(), new UTF8Encoding(true));
    }
}
