using Microsoft.AspNetCore.Mvc;

namespace MCCS1.Controllers
{
    public class DoctorDashboard : Controller
    {
        public IActionResult Dashboard()
        {
            // Ideally, fetch data counts dynamically from your database
            return View();
        }
    }
}
