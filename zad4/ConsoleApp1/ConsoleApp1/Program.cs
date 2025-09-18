using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Net;
using System.Text.Json;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ConsoleTests
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            string api = "QFBCPZ0LIPEBMUPS";
            string queryurl = $"https://www.alphavantage.co/query?function=CURRENCY_EXCHANGE_RATE&from_currency=USD&to_currency=PLN&apikey=${api}";


            WebClient strona = new WebClient();
            string info = strona.DownloadString(queryurl);


            int miejsce_kursu = info.IndexOf("5. Exchange Rate");
            int miejsce_czasu = info.IndexOf("6. Last Refreshed");

            string aktualny_kurs = info.Substring(miejsce_kursu + 20, 10);
            string last_refresh_time = info.Substring(miejsce_czasu + 22, 19);


            Console.Write("Podaj kwote w PLN: ");

            var kwota = Console.ReadLine();

            var dolary = Convert.ToDouble(kwota) / Convert.ToDouble(aktualny_kurs);
            Console.WriteLine(kwota + "PLN to " + dolary + "USD");
            Console.WriteLine("Data i czas pobrania ostaniej wartości dla kursu PLN TO USD: " + last_refresh_time);


        }
    }
}