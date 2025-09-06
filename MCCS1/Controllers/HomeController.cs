using System.Diagnostics;
using MCCS1.Models;
using Microsoft.AspNetCore.Mvc;

namespace MCCS1.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");

            if (motherId.HasValue)
            {
                // ?????? ??????? ???????? ????? ??????
                return View();
            }
            else
            {
                // ?? ???? ????? ??? ??????? ??? ???? ????? ??????
                return RedirectToAction("Login", "Account");
            }

        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
