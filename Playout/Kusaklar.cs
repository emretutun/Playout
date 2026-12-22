namespace Playout;

/// <summary>Reklam kusaklari: listede art arda duran ve ayni Kusak adini tasiyan reklam / tanitim satirlari.</summary>
public static class Kusaklar
{
    public static bool Girebilir(Oge o) => o.Tur is Tur.Reklam or Tur.Tanıtım;

    public static string YeniAd(IEnumerable<Oge> l)
    {
        var adlar = l.Select(x => x.Kusak).ToHashSet();
        int n = 1; while (adlar.Contains($"Kuşak {n}")) n++;
        return $"Kuşak {n}";
    }

    /// <summary>i. satirin kusaginin ilk ve son satiri; kusakta degilse satirin kendisi.</summary>
    public static (int Bas, int Son) Aralik(IList<Oge> l, int i)
    {
        int b = i, s = i; string k = l[i].Kusak;
        if (k != "") { while (b > 0 && l[b - 1].Kusak == k) b--; while (s + 1 < l.Count && l[s + 1].Kusak == k) s++; }
        return (b, s);
    }

    /// <summary>Satiri ve bitisigindeki, kusagi olmayan reklam / tanitimlari tek kusak yapar. Yapilamazsa null.</summary>
    public static string? Olustur(IList<Oge> l, int i)
    {
        bool Uygun(int j) => j >= 0 && j < l.Count && Girebilir(l[j]) && l[j].Kusak == "";
        if (!Uygun(i)) return null;
        int b = i, s = i; while (Uygun(b - 1)) b--; while (Uygun(s + 1)) s++;
        string ad = YeniAd(l);
        for (int j = b; j <= s; j++) l[j].Kusak = ad;
        return ad;
    }

    public static void Dagit(IList<Oge> l, int i) { var (b, s) = Aralik(l, i); for (int j = b; j <= s; j++) l[j].Kusak = ""; }

    /// <summary>
    /// bas..son satirlarini 'hedef' satirinin yerine tasir (asagi giderken altina, yukari giderken ustune). Kusagin ortasina
    /// yalnizca reklam / tanitim girer ve o kusaga katilir; digerleri kusagin disina konur. Yeni bas konumunu dondurur.
    /// </summary>
    public static int Tasi(IList<Oge> l, int bas, int son, int hedef)
    {
        if (hedef >= bas && hedef <= son || hedef < 0 || hedef >= l.Count) return bas;
        bool asagi = hedef > son, tek = bas == son;
        var parca = Enumerable.Range(bas, son - bas + 1).Select(j => l[j]).ToList();
        for (int j = son; j >= bas; j--) l.RemoveAt(j);
        int y = asagi ? hedef - parca.Count + 1 : hedef;

        string Ad(int j) => j >= 0 && j < l.Count ? l[j].Kusak : "";
        bool Ortasi(int j) => Ad(j) != "" && Ad(j) == Ad(j - 1);
        bool katilir = tek && Girebilir(parca[0]);
        if (!katilir) while (Ortasi(y)) y += asagi ? 1 : -1;
        if (tek)
        {
            var o = parca[0];
            if (katilir && Ortasi(y)) o.Kusak = Ad(y);
            else if (o.Kusak != "" && o.Kusak != Ad(y) && o.Kusak != Ad(y - 1)) o.Kusak = "";   // kusagindan ayrildi
        }
        for (int j = 0; j < parca.Count; j++) l.Insert(y + j, parca[j]);
        return y;
    }

    /// <summary>Program ve canli satirlari kusaktan cikarir; bolunen kusagin ikinci parcasina yeni ad verir.</summary>
    public static void Duzelt(IList<Oge> l)
    {
        foreach (var o in l) if (o.Kusak != "" && !Girebilir(o)) o.Kusak = "";
        var gorulen = new HashSet<string>();
        for (int i = 0; i < l.Count; i++)
        {
            if (l[i].Kusak == "") continue;
            var (_, son) = Aralik(l, i);
            if (!gorulen.Add(l[i].Kusak))
            {
                string ad = YeniAd(l); gorulen.Add(ad);
                for (int j = i; j <= son; j++) l[j].Kusak = ad;
            }
            i = son;
        }
    }
}
