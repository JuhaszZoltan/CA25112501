class Donto
{
    public RomaiSorszam Sorszam { get; set; }
    public DateTime Datum { get; set; }
    public string GyoztesCsapat { get; set; }
    public string EredmenyString { get; private set; }
    public (int GyoztesPont, int VesztesPont) Eredmeny
    {
        get
        {
            var v = EredmenyString.Split('-');
            int gyoztes = int.Parse(v[0]);
            int vesztes = int.Parse(v[1]);
            return (gyoztes, vesztes);
        }
    }
    public string VesztesCsapat { get; set; }
    public string Helyszin { get; set; }
    public string VarosAllam { get; set; }
    public int Nezoszam { get; set; }

    public override string ToString() =>
        $"\tSorszám (dátum): {Sorszam.ArabSsz} ({Datum:yyyy.MM.dd.})\n" +
        $"\tGyőztes csapat: {GyoztesCsapat}, szerzett pontok: {Eredmeny.GyoztesPont}\n" +
        $"\tVesztes csapat: {VesztesCsapat}, szerzett pontok: {Eredmeny.VesztesPont}\n" +
        $"\tHelyszín: {Helyszin}\n" +
        $"\tVáros, állam: {VarosAllam}\n" +
        $"\tNézőszám: {Nezoszam}";

    public Donto(string sorszam, string datum, string gyoztesCsapat, string eredmenyString, string vesztesCsapat, string helyszin, string varosAllam, string nezoszam)
    {
        Sorszam = new RomaiSorszam(sorszam);
        Datum = DateTime.Parse(datum);
        GyoztesCsapat = gyoztesCsapat;
        EredmenyString = eredmenyString;
        VesztesCsapat = vesztesCsapat;
        Helyszin = helyszin;
        VarosAllam = varosAllam;
        Nezoszam = int.Parse(nezoszam);
    }
}