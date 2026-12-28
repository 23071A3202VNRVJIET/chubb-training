using Microsoft.AspNetCore.Mvc;

namespace Mvc.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Book()
        {
            TempData["Message"] = "Your hotel reservation is confirmed!";
            ViewData["HotelName"] = "Grand Taj Hotel";
            ViewBag.RoomType = "Deluxe Suite";

            return RedirectToAction("Confirmation");
        }

        public IActionResult Confirmation()
        {
            // Option A: Read normally + Keep() so it survives the next refresh
            // ViewBag.TempMsg = TempData["Message"];
            // TempData.Keep("Message");

            // Option B: Peek() reads the value without marking it for deletion
            ViewBag.PeekedMessage = TempData.Peek("Message");

            return View();
        }
    }
}