using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Data;
using MyPortfolio.Models;
using System.Diagnostics;

namespace MyPortfolio.Controllers
{
    public class HomeController : Controller
    {
        // GET: /  or  /Home/Index
        public IActionResult Index()
        {
            var featured = ProjectData.All.FirstOrDefault(p => p.IsFeatured)
                           ?? ProjectData.All.FirstOrDefault();

            var model = new HomeViewModel
            {
                FeaturedProject = featured
            };

            return View(model);
        }

        // GET: /Home/About
        public IActionResult About()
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