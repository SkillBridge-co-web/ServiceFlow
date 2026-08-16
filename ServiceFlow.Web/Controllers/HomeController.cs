using Microsoft.AspNetCore.Mvc;

namespace ServiceFlow.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(
            ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

       

        [ResponseCache(
            Duration = 0,
            Location = ResponseCacheLocation.None,
            NoStore = true)]
        public IActionResult Error(string? message)
        {
            ViewBag.ErrorMessage =
                string.IsNullOrWhiteSpace(message)
                    ? "An unexpected error occurred."
                    : message;

            return View();
        }
    }
}