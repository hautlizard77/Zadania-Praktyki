using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace Zamiana
{
    class Program
    {
        static void Main(string[] args)
        {
            string nazwa_pliku = "text.txt";
            string zawartoscPliku = File.ReadAllText(nazwa_pliku);

            string czas = DateTime.Today.ToString("yyyy_MM_dd");

            string zamiana = zawartoscPliku.Replace("praca", "job");

            nazwa_pliku = nazwa_pliku.Substring(0, nazwa_pliku.Length - 4);
            nazwa_pliku+="_"+czas+"_changed.txt";

            File.WriteAllText(nazwa_pliku, zamiana);

        }
    }
}