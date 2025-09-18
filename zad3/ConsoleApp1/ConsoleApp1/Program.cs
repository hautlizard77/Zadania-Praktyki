using System;
using System.IO;
using System.Text;

class Program
{
    static void Main()
    {
        string[] imiona = { "Ania", "Kasia", "Basia", "Zosia" };
        string[] nazwiska = { "Kowalska", "Nowak" };
        int count = 100;
        string dir = @"C:\test";

        Directory.CreateDirectory(dir);

        string timestamp = DateTime.Now.ToString("yyyy_MM_dd_HH_mm_ss");
        string path = Path.Combine(dir, $"users-{timestamp}.csv");

        var rnd = new Random();
        var sb = new StringBuilder();

        sb.AppendLine("LP,Imie,Nazwisko,RokUrodzenia");

        for (int i = 1; i <= count; i++)
        {
            string imie = imiona[rnd.Next(imiona.Length)];
            string nazwisko = nazwiska[rnd.Next(nazwiska.Length)];
            int rok = rnd.Next(1990, 2001);
            sb.AppendLine($"{i},{imie},{nazwisko},{rok}");
        }

        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine($"Wygenerowano plik: {path}");
    }
}

