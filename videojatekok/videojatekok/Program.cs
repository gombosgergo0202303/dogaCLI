using System.Globalization;
List<Videojatek> jatekok = [];

#region read file
#nullable disable

const string FilePath = "..\\..\\..\\data\\videogames.csv";

using StreamReader sr = new(FilePath);
_ = sr.ReadLine();
while (!sr.EndOfStream)
{
    var t = sr.ReadLine().Split(',');
    jatekok.Add(new()
    {
        Cim = t[0],
        Mufaj = t[1],
        KiadasDatum = DateTime.Parse(t[2]),
        AktivJatekosok = int.Parse(t[3]),
        Ertekeles = float.Parse(t[4].Replace('.', ','))
    });
}
#endregion


//1. feladat:
var feladat1 = jatekok.Count(j => j.Ertekeles > 4.5f);
Console.WriteLine($"feladat1: játékok száma a 4.5-nél jobb értékelés: {feladat1} db");


//2. feladat:
var feladat2 = jatekok.MaxBy(j => j.AktivJatekosok);
Console.WriteLine($"feladat2: A legtöbbet játszott játék:\n{feladat2}");

//3. feladat:
var feladat3 = jatekok.Any(j => j.KiadasDatum < new DateTime(2020, 1,1));
Console.WriteLine($"feladat3: Vannak 2020 előtti játékok:{feladat3}");

//4. feladat:
var feladat4 = jatekok.Average(j => j.Ertekeles);
Console.WriteLine($"feladat4: Átlagos értékelés: {feladat4:0.0}");

//5. feladat:
var feladat5 = jatekok.Single(j => j.Cim == "Cyber City 2077");
Console.WriteLine($"feladat5: \n{feladat5}");

//6. feladat:
var feladat6 = jatekok.Where(j => j.Mufaj == "RPG").OrderByDescending(j => j.KiadasDatum);
Console.WriteLine($"feladat6: RPG játékok kiadás szerint csökkenő:");
foreach (var j in feladat6)
    Console.WriteLine($"{j}\n");

//7. feladat:
var feladat7 = jatekok.OrderByDescending(j => j.Ertekeles).Take(3);
Console.WriteLine($"feladat7: Top 3 játék:");
foreach (var j in feladat7)
    Console.WriteLine($"{j}\n");

//8. feladat:
var feladat8 = jatekok.Where(j => j.KiadasDatum.Year >= 2022).Average(j => j.AktivJatekosok);
Console.WriteLine($"feladat8: Átlagos játékosszám 2022től: {feladat8:0.0}");

//10. feladat:
var feladat10 = jatekok.GroupBy(j => j.Mufaj).Select(jr => jr.MaxBy(j => j.Ertekeles));
Console.WriteLine($"feladat10: Legjobb játék műfajonként:");
foreach (var j in feladat10)
    Console.WriteLine($"{j}\n");