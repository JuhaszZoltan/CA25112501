using System.Text;

const string Forras = "..\\..\\..\\resources\\SuperBowl.txt";
const string FilebaIras = "..\\..\\..\\resources\\SuperBowlNew.txt";

List<Donto> dontok = [];

using StreamReader sr = new(Forras);

_ = sr.ReadLine();

while(!sr.EndOfStream)
{
    var v = sr.ReadLine().Split(';');
    dontok.Add(new(
        sorszam: v[0],
        datum: v[1],
        gyoztesCsapat: v[2],
        eredmenyString: v[3],
        vesztesCsapat: v[4],
        helyszin: v[5],
        varosAllam: v[6],
        nezoszam: v[7]));
}

Console.WriteLine($"f1.: dontok szama: {dontok.Count} db");

var f2 = dontok.Average(d => d.Eredmeny.GyoztesPont - d.Eredmeny.VesztesPont);
Console.WriteLine($"f2.: atlagos pontkulonbsg: {f2:0.0} pont");

var f3 = dontok.MaxBy(d => d.Nezoszam);
Console.WriteLine($"a legtobb nezo ezen a donton volt: \n{f3}");

using StreamWriter sw = new(FilebaIras, append: false, Encoding.UTF8);

sw.WriteLine("Ssz;Dátum;Győztes;Eredmény;Vesztes;Nézőszám");
Dictionary<string, int> reszvetel = [];

foreach (var donto in dontok)
{
    _ = reszvetel.TryAdd(donto.GyoztesCsapat, 0);
    _ = reszvetel.TryAdd(donto.VesztesCsapat, 0);
    reszvetel[donto.GyoztesCsapat]++;
    reszvetel[donto.VesztesCsapat]++;

    sw.WriteLine(
        $"{donto.Sorszam.ArabSsz};" +
        $"{donto.Datum:yyyy.MM.dd.};" +
        $"{donto.GyoztesCsapat} ({reszvetel[donto.GyoztesCsapat]});" +
        $"{donto.EredmenyString};" +
        $"{donto.VesztesCsapat} ({reszvetel[donto.VesztesCsapat]});" +
        $"{donto.Nezoszam}");
}

