using System;
using System.IO;
using static System.Net.Mime.MediaTypeNames;

namespace HelloWorld
{
    class Program
    {
        static void Main(string[] args)
        {
            int licznik = 0;
            string zawartoscPliku = File.ReadAllText(@"C:\test\test_Jakub_Siczek.txt");

            foreach (char literka in zawartoscPliku)
            {
                if (literka == 'a') licznik++;
            }

            Console.WriteLine(licznik);

        }
    }
}