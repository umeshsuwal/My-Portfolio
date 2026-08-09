using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;
using MyPortfolio.Data;

namespace MyPortfolio.Controllers
{
    public class ProjectsController : Controller
    {
        // GET: /Projects
        public IActionResult Index()
        {
            return View(ProjectData.All);
        }

        // GET: /Projects/Details/2
        public IActionResult Details(int id)
        {
            var project = ProjectData.All.FirstOrDefault(p => p.Id == id);
            if (project == null) return NotFound();
            return View(project);
        }
    }
}
