using System.Globalization;
using System.Text;
using Application;
using Application.Abstractions;
using Application.Racuni;

namespace Infrastructure.Dokumenti;

public class RacunPdfGenerator : IRacunPdfGenerator
{
    private static readonly Dictionary<char, (byte Kod, string Ime)> Slova = new()
    {
        ['č'] = (128, "ccaron"), ['ć'] = (129, "cacute"), ['š'] = (130, "scaron"),
        ['ž'] = (131, "zcaron"), ['đ'] = (132, "dcroat"), ['Č'] = (133, "Ccaron"),
        ['Ć'] = (134, "Cacute"), ['Š'] = (135, "Scaron"), ['Ž'] = (136, "Zcaron"),
        ['Đ'] = (137, "Dcroat"), ['€'] = (138, "Euro"),
    };

    public byte[] Napravi(RacunDto racun)
    {
        var s = new StringBuilder();
        s.Append("1 0.48 0.1 rg 0 790 595 52 re f\n");
        s.Append("1 1 1 rg\n");
        Tekst(s, "Moj Basket", 50, 808, 22, debelo: true);
        s.Append("0 0 0 rg\n");

        var datum = Vreme.UtcULokalno(racun.Datum);

        int y = 740;
        Tekst(s, $"Račun br. {racun.Kod}", 50, y, 16, debelo: true);
        Tekst(s, $"Datum kupovine: {datum:dd.MM.yyyy. HH:mm}", 50, y -= 30, 11);
        Tekst(s, $"Kupac: {racun.Kupac}", 50, y -= 18, 11);
        Tekst(s, $"{racun.Domacin} - {racun.Gost}", 50, y -= 42, 15, debelo: true);
        Tekst(s, $"{racun.Dvorana}, {racun.Pocetak:dd.MM.yyyy. HH:mm}", 50, y -= 20, 11);

        y -= 45;
        Tekst(s, "Sedište", 50, y, 11, debelo: true);
        Tekst(s, "Zona", 200, y, 11, debelo: true);
        Tekst(s, "Cena", 470, y, 11, debelo: true);
        s.Append($"0.8 G 50 {y - 8} m 545 {y - 8} l S\n");
        foreach (var karta in racun.Karte)
        {
            y -= 26;
            Tekst(s, karta.Sjediste, 50, y, 11);
            Tekst(s, karta.Zona, 200, y, 11);
            Tekst(s, $"{karta.Cena} €", 470, y, 11);
        }
        y -= 16;
        s.Append($"0.8 G 50 {y} m 545 {y} l S\n");
        Tekst(s, "Ukupno", 50, y -= 28, 14, debelo: true);
        Tekst(s, $"{racun.Ukupno} €", 470, y, 14, debelo: true);

        return Spakuj(s.ToString());
    }

    private static void Tekst(StringBuilder s, string tekst, int x, int y, int velicina, bool debelo = false)
    {
        s.Append($"BT /{(debelo ? "F2" : "F1")} {velicina} Tf {x} {y} Td (");
        foreach (char c in tekst)
        {
            if (Slova.TryGetValue(c, out var slovo)) s.Append('\\').Append(Convert.ToString(slovo.Kod, 8));
            else if (c is '(' or ')' or '\\') s.Append('\\').Append(c);
            else s.Append(c is >= ' ' and <= '~' ? c : '?');
        }
        s.Append(") Tj ET\n");
    }

    private static byte[] Spakuj(string sadrzaj)
    {
        var imena = string.Join(" ", Slova.Values.Select(v => "/" + v.Ime));
        var kodiranje = $"<< /Type /Encoding /BaseEncoding /WinAnsiEncoding /Differences [128 {imena}] >>";
        string[] objekti =
        [
            "<< /Type /Catalog /Pages 2 0 R >>",
            "<< /Type /Pages /Kids [3 0 R] /Count 1 >>",
            "<< /Type /Page /Parent 2 0 R /MediaBox [0 0 595 842] /Contents 4 0 R " +
                "/Resources << /Font << /F1 5 0 R /F2 6 0 R >> >> >>",
            $"<< /Length {sadrzaj.Length} >>\nstream\n{sadrzaj}\nendstream",
            $"<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica /Encoding {kodiranje} >>",
            $"<< /Type /Font /Subtype /Type1 /BaseFont /Helvetica-Bold /Encoding {kodiranje} >>",
        ];

        var pdf = new StringBuilder("%PDF-1.4\n");
        var pozicije = new List<int>();
        for (int i = 0; i < objekti.Length; i++)
        {
            pozicije.Add(pdf.Length);
            pdf.Append($"{i + 1} 0 obj\n{objekti[i]}\nendobj\n");
        }
        int xref = pdf.Length;
        pdf.Append($"xref\n0 {objekti.Length + 1}\n0000000000 65535 f \n");
        foreach (int p in pozicije)
            pdf.Append(p.ToString("D10", CultureInfo.InvariantCulture)).Append(" 00000 n \n");
        pdf.Append($"trailer\n<< /Size {objekti.Length + 1} /Root 1 0 R >>\nstartxref\n{xref}\n%%EOF");
        return Encoding.ASCII.GetBytes(pdf.ToString());
    }
}
