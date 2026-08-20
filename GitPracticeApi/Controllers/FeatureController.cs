using Microsoft.AspNetCore.Mvc;

namespace GitPracticeApi.Controllers
{
    public class Feature : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
