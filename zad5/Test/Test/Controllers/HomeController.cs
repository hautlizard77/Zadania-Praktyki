using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Text;
using Test.Models;
using System;
using System.IO;
using System.Text;

namespace Test.Controllers
{
    public class HomeController : Controller
    {
        
        private readonly ILogger<HomeController> _logger;

        private readonly KlientDBContext _context;

        public HomeController(ILogger<HomeController> logger, KlientDBContext context)
        {
            _context = context;
            _logger = logger;
        }

        public ActionResult CreateForm(Klient model)
        {

            _context.Klienci.Add(model);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        

        public IActionResult Edit(int id)
        {
            var klientInDb = _context.Klienci.SingleOrDefault(Klient => Klient.Id == id);
            return View(klientInDb);
        }
        public ActionResult EditClient(Klient model)
        {
            var klientInDb = _context.Klienci.SingleOrDefault(k => k.Id == model.Id);
            if (klientInDb == null)
            {
                return NotFound();
            }

            klientInDb.Name = model.Name;
            klientInDb.Surname = model.Surname;
            klientInDb.PESEL = model.PESEL;
            klientInDb.BirthYear = model.BirthYear;
            klientInDb.Gender = model.Gender;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Index()
        {
            var allKlienci= _context.Klienci.ToList();

            return View(allKlienci);
        }

        public IActionResult Export()
        {
                string dir = @"..\";
                Directory.CreateDirectory(dir);

                string path = Path.Combine(dir, $"users.csv");

                var sb = new StringBuilder();

            sb.AppendLine("ID,Name,Surname,PESEL,BirthYear,Gender");
            
            foreach (var os in _context.Klienci)
            {
                sb.AppendLine($"{os.Id}, {os.Name},{os.Surname},{os.PESEL},{os.BirthYear}, {os.Gender}");
            }
                


            System.IO.File.WriteAllText(path, sb.ToString(), new UTF8Encoding(false));
            Console.WriteLine($"Wygenerowano plik: {path}");

            byte[] bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", "users.csv");
        }

        public async Task<IActionResult> Import(IFormFile file)
        {
            if (file == null || file.Length == 0)
            {
                ModelState.AddModelError("", "Nie wybrano pliku CSV.");
                return RedirectToAction("Index");
            }

            var rows = new List<string>();

            using (var stream = file.OpenReadStream())
            using (var reader = new StreamReader(stream, Encoding.UTF8))
            {
                string? line;

                await reader.ReadLineAsync();

                while ((line = await reader.ReadLineAsync()) != null)
                {
                    var columns = line.Split(',');

                    var elo = new Klient  
                    {
                        Name = columns[1],
                        Surname = columns[2],
                        PESEL = columns[3],
                        BirthYear = int.Parse(columns[4]),  
                        Gender = int.Parse(columns[5])
                    };

                    _context.Klienci.Add(elo);
                }

                await _context.SaveChangesAsync();
            }


            ViewBag.Rows = rows;
            return RedirectToAction("Index");
        }

        public IActionResult Delete(int id)
        {
            var klientInDb = _context.Klienci.SingleOrDefault(Klient => Klient.Id == id);
            _context.Klienci.Remove(klientInDb);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }



        public IActionResult Privacy()
        {
            return View();
        }


        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
