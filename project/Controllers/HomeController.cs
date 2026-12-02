using Microsoft.AspNetCore.Mvc;
using project.AppData;
using project.Models;
using System.Collections.Generic;
using System.Diagnostics;

namespace project.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDBContext _db;

        public HomeController(ILogger<HomeController> logger, AppDBContext context)
        {
            _logger = logger;
            this._db = context; 
        }
        public IActionResult Index()
        {
            List<Product> prolist = this._db.Products.ToList();
            return View(prolist);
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
