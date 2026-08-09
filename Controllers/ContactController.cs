using Microsoft.AspNetCore.Mvc;
using MyPortfolio.Models;

namespace MyPortfolio.Controllers
{
    public class ContactController : Controller
    {
        // GET: /Contact
        public IActionResult Index()
        {
            return View(new ContactModel());
        }

        // POST: /Contact
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(ContactModel model)
        {
            if (!ModelState.IsValid)
            {
                // Redisplay the form with validation messages
                return View(model);
            }

            // TODO: send an email, save to DB, etc.
            // For now, just show a success message.
            ViewBag.SubmittedName = model.Name;
            return View("ThankYou");
        }
    }
}
