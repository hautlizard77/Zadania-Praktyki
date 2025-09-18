using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Test.Models;

namespace Test.Controllers
{
    public class TestController : Controller
    {
        private readonly HomeController _klientService;
        // GET: HomeController1/Create
        public ActionResult Create()
        {
            return View();
        }

        



    }
}
