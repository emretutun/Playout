using System.Net.Sockets;
using System.Text;
namespace Playout;

/// <summary>Viz Engine komut baglantisi. Bilerek yalnizca bu bilgisayardaki engine'e baglanir.</summary>
public sealed class VizBaglanti(int port = 6100) : IDisposable
{
    readonly object kilit = new();
    TcpClient? tcp; int no;

    public string Gonder(string komut)
    {
        lock (kilit)
        {
            try
            {
                if (tcp == null)
                {
                    var t = new TcpClient { ReceiveTimeout = 5000, SendTimeout = 5000, NoDelay = true };
                    if (!t.ConnectAsync("127.0.0.1", port).Wait(3000)) { t.Dispose(); throw new IOException($"Viz'e bağlanılamadı (127.0.0.1:{port})"); }
                    tcp = t;
                }
                var s = tcp.GetStream();
                string kimlik = (++no).ToString();
                s.Write(Encoding.UTF8.GetBytes($"{kimlik} {komut}\0"));
                using var ms = new MemoryStream();
                for (int b; (b = s.ReadByte()) != 0;) { if (b < 0) throw new IOException("Viz bağlantıyı kapattı"); ms.WriteByte((byte)b); }
                string y = Encoding.UTF8.GetString(ms.ToArray());
                if (!y.StartsWith(kimlik)) throw new IOException("Beklenmeyen Viz cevabi: " + y);
                y = y[kimlik.Length..].Trim();
                if (y.StartsWith("ERROR")) throw new InvalidOperationException(y);
                return y;
            }
            catch (Exception e) when (e is not InvalidOperationException)
            {
                tcp?.Dispose(); tcp = null;
                throw e is IOException ? e : new IOException(e.GetBaseException() is SocketException { SocketErrorCode: SocketError.ConnectionRefused } ? $"Viz'e bağlanılamadı (127.0.0.1:{port}), Viz açık mı?" : "Viz bağlantısı: " + e.GetBaseException().Message, e);
            }
        }
    }
    public void Dispose() { lock (kilit) { tcp?.Dispose(); tcp = null; } }
}
