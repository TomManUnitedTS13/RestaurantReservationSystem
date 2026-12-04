using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace RestaurantReservationSystem.Controllers
{
    public class ReservationController : Controller
    {
        [Authorize(Roles = "Customer")]
        public IActionResult MyReservations()
        {
            return View();
        }

        [Authorize(Roles = "Admin,Staff")]
        public IActionResult Manage()
        {
            return View();
        }
    }
}
