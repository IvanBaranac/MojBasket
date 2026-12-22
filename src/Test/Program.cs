using System.Collections.Concurrent;
using System.Diagnostics;
using System.Net.Http.Json;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;

var mod = args.ElementAtOrDefault(0) ?? "";
var url = args.ElementAtOrDefault(1) ?? "http://localhost:5050";
var http = new HttpClient(new SocketsHttpHandler { MaxConnectionsPerServer = 1000 }) { BaseAddress = new Uri(url) };
var prijava = await http.PostAsJsonAsync("/api/auth/login",
    new { email = "ivan.baranac@gmail.com", lozinka = "ivan1234" });
prijava.EnsureSuccessStatusCode();
var token = (await prijava.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("token").GetString()!;
http.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
var sat = Stopwatch.StartNew();
var kupljeno = new ConcurrentDictionary<string, double>();
var kasnjenja = new ConcurrentBag<double>();
var svaSjedista = "ABCDEFGH".SelectMany(r => Enumerable.Range(1, 14).Select(b => $"{r}{b}")).ToArray();

switch (mod)
{
    case "polling": await Polling(); break;
    case "signalr": await SignalRTest(); break;
    case "prekid": await Prekid(); break;
    case "kapacitet": await Kapacitet(int.Parse(args.ElementAtOrDefault(2) ?? "1000")); break;
    default: Console.WriteLine("Upotreba: dotnet run -- polling|signalr|prekid|kapacitet [url] [brojKorisnika]"); break;
}

async Task<bool> Kupi(int utakmica, string sjediste)
{
    kupljeno[sjediste] = sat.Elapsed.TotalMilliseconds;
    var odgovor = await http.PostAsJsonAsync($"/api/utakmice/v1/{utakmica}/kupi",
        new { sjedista = new[] { sjediste } });
    return odgovor.IsSuccessStatusCode;
}

async Task Kupac(int utakmica, int koliko)
{
    await Task.Delay(3000);
    for (int i = 0; i < koliko; i++)
    {
        if (!await Kupi(utakmica, svaSjedista[i]))
            throw new Exception("Kupovina odbijena. Ugasi aplikaciju, obriši basket.db i pokreni je ponovo.");
        await Task.Delay(Random.Shared.Next(1500, 2500));
    }
}

void Ispisi(string naslov)
{
    var v = kasnjenja.Order().ToArray();
    if (v.Length == 0) { Console.WriteLine("Nema merenja."); return; }
    Console.WriteLine($"--- {naslov} ---");
    Console.WriteLine($"Isporučenih obaveštenja: {v.Length}");
    Console.WriteLine($"Kašnjenje prosek: {v.Average():F0} ms");
    Console.WriteLine($"Kašnjenje p50:     {v[v.Length / 2]:F0} ms");
    Console.WriteLine($"Kašnjenje p95:     {v[(int)(v.Length * 0.95)]:F0} ms");
    Console.WriteLine($"Kašnjenje max:     {v[^1]:F0} ms");
}

async Task Polling()
{
    const int utakmica = 2, klijenata = 50;
    int zahteva = 0;
    using var kraj = new CancellationTokenSource(TimeSpan.FromSeconds(60));

    async Task Klijent()
    {
        var vidio = new HashSet<string>();
        try
        {
            await Task.Delay(Random.Shared.Next(2000), kraj.Token);
            using var tajmer = new PeriodicTimer(TimeSpan.FromSeconds(2));
            do
            {
                var slobodna = (await http.GetFromJsonAsync<string[]>(
                    $"/api/utakmice/v1/{utakmica}/slobodna-mesta", kraj.Token))!.ToHashSet();
                Interlocked.Increment(ref zahteva);
                var sada = sat.Elapsed.TotalMilliseconds;
                foreach (var (s, kada) in kupljeno)
                    if (!slobodna.Contains(s) && vidio.Add(s))
                        kasnjenja.Add(sada - kada);
            } while (await tajmer.WaitForNextTickAsync(kraj.Token));
        }
        catch (OperationCanceledException) { }
    }

    Console.WriteLine("50 klijenata, polling na 2 s, traje 60 sekundi...");
    var svi = Enumerable.Range(0, klijenata).Select(_ => Klijent()).ToList();
    svi.Add(Kupac(utakmica, 25));
    await Task.WhenAll(svi);
    Console.WriteLine($"GET zahteva ka serveru: {zahteva}");
    Ispisi("POLLING");
}

async Task SignalRTest()
{
    const int utakmica = 3, klijenata = 50;
    int poruka = 0;
    Console.WriteLine("50 klijenata, SignalR, traje 60 sekundi...");

    var klijenti = new List<Klijent>();
    for (int i = 0; i < klijenata; i++)
    {
        var vidio = new HashSet<string>();
        var k = await Klijent.Spoji(url, token, utakmica, sjedista =>
        {
            Interlocked.Increment(ref poruka);
            var sada = sat.Elapsed.TotalMilliseconds;
            foreach (var s in sjedista)
                if (kupljeno.TryGetValue(s, out var kada) && vidio.Add(s)) kasnjenja.Add(sada - kada);
        });
        klijenti.Add(k);
    }

    await Task.WhenAll(Kupac(utakmica, 25), Task.Delay(60_000));
    Console.WriteLine($"GET zahteva ka serveru: 0");
    Console.WriteLine($"Otvorenih konekcija: {klijenti.Count}, poruka poslano klijentima: {poruka}");
    Ispisi("SIGNALR");
    foreach (var k in klijenti) k.Ugasi();
}

async Task Prekid()
{
    const int utakmica = 4;
    int primljeno = 0;
    var k = await Klijent.Spoji(url, token, utakmica, _ => Interlocked.Increment(ref primljeno));
    Console.WriteLine("1) Klijent je spojen. Kupujem A1...");
    await Kupi(utakmica, "A1");
    await Task.Delay(1000);
    Console.WriteLine($"   Primljeno poruka: {primljeno}");

    Console.WriteLine("2) Prekidam vezu na 10 sekundi. U međuvremenu se kupe A2, A3, A4...");
    k.Ugasi();
    primljeno = 0;
    foreach (var s in new[] { "A2", "A3", "A4" })
    {
        await Task.Delay(3300);
        await Kupi(utakmica, s);
    }

    Console.WriteLine("3) Klijent se spaja ponovo...");
    k = await Klijent.Spoji(url, token, utakmica, _ => Interlocked.Increment(ref primljeno));
    await Task.Delay(2000);
    Console.WriteLine($"   Poruka primljeno za A2, A3, A4: {primljeno}   <-- propušteno!");
    Console.WriteLine($"   Stanje koje vrati Prati():      {string.Join(", ", k.Pocetno.Order())}   <-- zato se traži snapshot");
    k.Ugasi();
}

async Task Kapacitet(int koliko)
{
    const int utakmica = 1;
    var klijenti = new ConcurrentBag<Klijent>();
    int primili = 0, palo = 0;
    var trajanja = new ConcurrentBag<double>();
    double start = 0;
    string trenutno = "";

    Console.WriteLine($"Otvaram {koliko} WebSocket konekcija...");
    var spajanje = Stopwatch.StartNew();
    await Parallel.ForEachAsync(Enumerable.Range(0, koliko),
        new ParallelOptions { MaxDegreeOfParallelism = 100 }, async (_, _) =>
        {
            try
            {
                var vidio = new HashSet<string>();
                klijenti.Add(await Klijent.Spoji(url, token, utakmica, sjedista =>
                {
                    if (!sjedista.Contains(trenutno) || !vidio.Add(trenutno)) return;
                    trajanja.Add(sat.Elapsed.TotalMilliseconds - start);
                    Interlocked.Increment(ref primili);
                }));
            }
            catch { Interlocked.Increment(ref palo); }
        });
    Console.WriteLine($"Spojeno: {klijenti.Count}, neuspelo: {palo}, trajalo {spajanje.Elapsed.TotalSeconds:F1} s");
    await Task.Delay(5000);

    var svi = new List<double>();
    int ocekivano = 0;
    for (int i = 0; i < 10; i++)
    {
        trajanja.Clear();
        primili = 0;
        var zivih = klijenti.Count(x => x.Ziv);
        ocekivano += zivih;
        trenutno = svaSjedista[i];
        start = sat.Elapsed.TotalMilliseconds;
        if (!await Kupi(utakmica, svaSjedista[i]))
            throw new Exception("Kupovina odbijena. Ugasi aplikaciju, obriši basket.db i pokreni je ponovo.");
        for (int t = 0; t < 100 && primili < zivih; t++) await Task.Delay(100);
        svi.AddRange(trajanja);
        await Task.Delay(1500);
    }
    foreach (var t in svi) kasnjenja.Add(t);
    Console.WriteLine($"Žive konekcije na kraju: {klijenti.Count(x => x.Ziv)}");
    Console.WriteLine($"Obaveštenja isporučena: {svi.Count} / {ocekivano}");
    Ispisi($"{koliko} KORISNIKA, 10 kupovina");
    foreach (var k in klijenti) k.Ugasi();
}

class Klijent
{
    const char Kraj = '\u001e';
    readonly ClientWebSocket ws = new();
    readonly CancellationTokenSource cts = new();
    readonly SemaphoreSlim slanje = new(1);
    readonly TaskCompletionSource<string[]> snapshot = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public string[] Pocetno { get; private set; } = [];
    public bool Ziv => ws.State == WebSocketState.Open;

    public static async Task<Klijent> Spoji(string url, string token, int utakmica, Action<string[]> naPoruku)
    {
        var k = new Klijent();
        k.ws.Options.KeepAliveInterval = TimeSpan.Zero;
        var adresa = new Uri(url.Replace("http", "ws").TrimEnd('/') + "/hub/utakmice?access_token=" + Uri.EscapeDataString(token));
        using var rok = new CancellationTokenSource(TimeSpan.FromSeconds(30));
        await k.ws.ConnectAsync(adresa, rok.Token);
        await k.Posalji("{\"protocol\":\"json\",\"version\":1}");
        _ = k.Citaj(naPoruku);
        _ = k.Pinguj();
        await k.Posalji($"{{\"type\":1,\"invocationId\":\"1\",\"target\":\"Prati\",\"arguments\":[{utakmica}]}}");
        k.Pocetno = await k.snapshot.Task.WaitAsync(rok.Token);
        return k;
    }

    async Task Posalji(string json)
    {
        await slanje.WaitAsync();
        try
        {
            await ws.SendAsync(Encoding.UTF8.GetBytes(json + Kraj), WebSocketMessageType.Text, true, cts.Token);
        }
        finally { slanje.Release(); }
    }

    async Task Pinguj()
    {
        try
        {
            while (!cts.IsCancellationRequested)
            {
                await Task.Delay(10_000, cts.Token);
                await Posalji("{\"type\":6}");
            }
        }
        catch { }
    }

    async Task Citaj(Action<string[]> naPoruku)
    {
        var bafer = new byte[1024];
        var tekst = new StringBuilder();
        try
        {
            while (ws.State == WebSocketState.Open)
            {
                var r = await ws.ReceiveAsync(bafer, cts.Token);
                if (r.MessageType == WebSocketMessageType.Close) break;
                tekst.Append(Encoding.UTF8.GetString(bafer, 0, r.Count));
                int kraj;
                while ((kraj = tekst.ToString().IndexOf(Kraj)) >= 0)
                {
                    var json = tekst.ToString(0, kraj);
                    tekst.Remove(0, kraj + 1);
                    using var doc = JsonDocument.Parse(json);
                    if (!doc.RootElement.TryGetProperty("type", out var tip)) continue;
                    if (tip.GetInt32() == 3)
                        snapshot.TrySetResult(doc.RootElement.GetProperty("result").Deserialize<string[]>()!);
                    else if (tip.GetInt32() == 1)
                        naPoruku(doc.RootElement.GetProperty("arguments")[0]
                            .GetProperty("nedostupna").Deserialize<string[]>()!);
                }
            }
        }
        catch { }
    }

    public void Ugasi()
    {
        cts.Cancel();
        ws.Abort();
    }
}
