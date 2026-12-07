using Microsoft.AspNetCore.Mvc;

namespace MabatiProductionSolution.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Index", "Dashaboard", new { area = "Admin" });
        }
    }
}