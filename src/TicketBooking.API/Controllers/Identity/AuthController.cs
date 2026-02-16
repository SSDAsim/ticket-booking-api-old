using Microsoft.AspNetCore.Mvc;

namespace TicketBooking.API.Controllers.Identity
{
    public class AuthController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
