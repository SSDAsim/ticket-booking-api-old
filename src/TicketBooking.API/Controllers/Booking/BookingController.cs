using Microsoft.AspNetCore.Mvc;

namespace TicketBooking.API.Controllers.Booking
{
    public class BookingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
