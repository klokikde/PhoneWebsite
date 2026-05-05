using Microsoft.AspNetCore.Mvc;

namespace PhoneWebsite.Controllers
{
    public class DemoController : Controller
    {
        public IActionResult Index(int id)
        {
            return View(id);
        }
    }
}
