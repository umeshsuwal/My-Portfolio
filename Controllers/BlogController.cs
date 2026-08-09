using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;
using MyPortfolio.Data;

namespace MyPortfolio.Controllers
{
    public class BlogController : Controller
    {
        // GET: /Blog
        public IActionResult Index()
        {
            return View(BlogData.All.OrderByDescending(p => p.PublishedOn).ToList());
        }

        // GET: /Blog/Details/2
        public IActionResult Details(int id)
        {
            var post = BlogData.All.FirstOrDefault(p => p.Id == id);
            if (post == null) return NotFound();
            return View(post);
        }
    }
}
