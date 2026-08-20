using Microsoft.AspNetCore.Mvc;

namespace GitPracticeApi.Controllers
{
    public class LoginController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
