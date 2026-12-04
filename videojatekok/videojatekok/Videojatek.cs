internal class Videojatek
  {
    public string Cim {  get; set; }
    public string Mufaj { get; set; }
    public DateTime KiadasDatum { get; set; }
    public int AktivJatekosok {  get; set; }
    public float Ertekeles {  get; set; }

    public override string ToString() =>
        $"\tCím: {Cim}\n" +
        $"\tMűfaj: {Mufaj}\n" +
        $"\tKiadás: {KiadasDatum:yyyy-MM-dd}\n" +
        $"\tAktív játékosok: {AktivJatekosok}\n" +
        $"\tÉrtékelés: {Ertekeles}\n";
  }
