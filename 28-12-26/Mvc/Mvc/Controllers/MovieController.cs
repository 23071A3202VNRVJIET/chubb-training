using Microsoft.AspNetCore.Mvc;

namespace Mvc.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            ViewData["MovieName"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Science Fiction";
            ViewData["Duration"] = "169 minutes";
            ViewData["ReleaseYear"] = 2014;

            return View();
        }

        public IActionResult Recommendations()
        {
            ViewBag.Movies = new List<string>
            {
                "Inception",
                "The Martian",
                "Arrival",
                "Gravity",
                "Dune"
            };

            return View();
        }
    }
}