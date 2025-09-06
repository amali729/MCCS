using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data;

namespace MCCS1.Areas.LabDashboard.Controllers
{
    [Area("LabDashboard")]
    public class LabController : Controller
    {
        private readonly MCCS1Context _context;

        public LabController(MCCS1Context context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var samplesCount = await _context.MedicalTests.CountAsync();
            var testTypeCounts = await _context.MedicalTests
                .GroupBy(t => t.ExaminationType)
                .Select(g => new { Type = g.Key, Count = g.Count() })
                .ToListAsync();

            ViewBag.SamplesCount = samplesCount;
            ViewBag.TestTypeCounts = testTypeCounts; // تم إرسال البيانات بشكل صحيح

            // العودة إلى الـ View الافتراضي، لا حاجة للمسار الكامل إذا كان الاسم مطابقًا للـ Action
            return View("~/Areas/LabDashboard/Views/Index.cshtml");            // أو إذا كنت تفضل المسار الصريح (وهو صحيح أيضًا):
            // return View("~/Areas/LabDashboard/Views/Index.cshtml");
        }

        [HttpGet]
        public async Task<JsonResult> GetChartData()
        {
            var data = await _context.MedicalTests
                .GroupBy(t => t.ExaminationType)
                .Select(g => new { label = g.Key, count = g.Count() })
                .ToListAsync();

            var chartData = new
            {
                labels = data.Select(d => d.label).ToArray(),
                counts = data.Select(d => d.count).ToArray()
            };

            return Json(chartData);
        }
    }
}