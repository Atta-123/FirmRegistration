using Microsoft.AspNetCore.Mvc;

namespace GitPracticeApi.Controllers
{
    public class RegisterController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
