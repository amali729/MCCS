using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data; // تأكد من استبدال MCCS1.Data بالـ namespace الصحيح للـ DbContext الخاص بك

namespace MCCS1.Areas.AdminDashboard.Controllers
{
    // تأكد من وجود خاصية [Area("AdminDashboard")] على مستوى الكلاس أو على الـ Action
    [Area("AdminDashboard")]
    public class AdminController : Controller
    {
        private readonly MCCS1Context _context; // تأكد من أن هذا هو اسم الـ DbContext الخاص بك

        // Constructor لحقن الـ DbContext
        public AdminController(MCCS1Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var usersCount = await _context.Users.CountAsync();
            var reportsCount = await _context.ReportEntries.CountAsync();
            var healthProfilesCount = await _context.HealthProfiles.CountAsync();

            ViewBag.UsersCount = usersCount;
            ViewBag.ReportsCount = reportsCount;
            ViewBag.HealthProfilesCount = healthProfilesCount; // تأكد من تطابق اسم ViewBag هنا مع ما تستخدمه في الـ View

            return View();
        }
        public IActionResult Test()
        {
            return Content("Admin Area is working!");
        }

        [HttpGet]
        public async Task<JsonResult> GetChartData()
        {
            var usersCount = await _context.Users.CountAsync();
            var reportsCount = await _context.ReportEntries.CountAsync();
            var healthProfilesCount = await _context.HealthProfiles.CountAsync();

            var data = new
            {
                labels = new[] { "المستخدمون", "التقارير", "الملفات الصحية" },
                counts = new[] { usersCount, reportsCount, healthProfilesCount }
            };

            return Json(data);
        }
    }
}