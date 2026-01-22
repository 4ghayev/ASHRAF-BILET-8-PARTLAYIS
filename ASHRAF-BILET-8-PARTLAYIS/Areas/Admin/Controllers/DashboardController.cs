using Microsoft.AspNetCore.Mvc;

namespace ASHRAF_BILET_8_PARTLAYIS.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
