using MCCS1.ViewModels;
using MCCS1.Data;
using MCCS1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Controllers
{
    public class TipController : Controller  // ✅ لا تنسَ ترث من Controller
    {
        private readonly MCCS1Context _context;

        public TipController(MCCS1Context context)
        {
            _context = context;
        }
        public IActionResult Advice(string titleSearch, int? categorySearch)
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 🟢 هنا نحصل فقط على النصائح التي تخص هذا الدكتور فقط
            var advices = _context.Advices
                .Where(a => a.DoctorId == doctorId.Value)
                .AsQueryable();

            // 🟡 فلترة العنوان إذا كتب في البحث
            if (!string.IsNullOrEmpty(titleSearch))
            {
                advices = advices.Where(a => a.Title.Contains(titleSearch));
            }

            // 🟡 فلترة حسب التصنيف إذا تم تحديده
            if (categorySearch.HasValue)
            {
                advices = advices.Where(a => a.Category == categorySearch.Value);
            }

            ViewBag.TitleSearch = titleSearch;
            ViewBag.CategorySearch = categorySearch;

            return View(advices.ToList()); // ✅ ترجع النصائح الخاصة بالدكتور فقط
        }

        //public IActionResult Advice(string titleSearch, int? categorySearch)
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    var advices = _context.Advices
        //        .Where(a => a.DoctorId == doctorId.Value)
        //        .AsQueryable();

        //    if (!string.IsNullOrEmpty(titleSearch))
        //    {
        //        advices = advices.Where(a => a.Title.Contains(titleSearch));
        //    }

        //    if (categorySearch.HasValue)
        //    {
        //        advices = advices.Where(a => a.Category == categorySearch.Value);
        //    }

        //    // ✅ حذف شرط عدم عرض بيانات اليوم
        //    ViewBag.TitleSearch = titleSearch;
        //    ViewBag.CategorySearch = categorySearch;

        //    return View(advices.ToList());
        //}


        // ✅ GET: Create
        public IActionResult Create()
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return RedirectToAction("Login", "Account");

            return View();
        }

        // ✅ POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(AdviceViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var advice = new Advice
            {
                Title = model.Title,
                Content = model.Content,
                Images = model.Images ?? "default.jpg",
                Category = model.Category,
                DoctorId = doctorId.Value,
                Date = DateOnly.FromDateTime(DateTime.Now),
                Rating = 0
            };

            _context.Advices.Add(advice);
            _context.SaveChanges();

            // ✅ يذهب إلى صفحة عرض النصائح بعد الحفظ
            return RedirectToAction(nameof(Advice));
        }

        // ✅ GET: Edit
        public IActionResult Edit(int id)
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return RedirectToAction("Login", "Account");

            var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
            if (advice == null)
                return NotFound();

            var model = new AdviceViewModel
            {
                Title = advice.Title,
                Content = advice.Content,
                Images = advice.Images,
                Category = advice.Category
            };

            return View(model);
        }

        // ✅ POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, AdviceViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return RedirectToAction("Login", "Account");

            var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
            if (advice == null)
                return NotFound();

            advice.Title = model.Title;
            advice.Content = model.Content;
            advice.Images = string.IsNullOrEmpty(model.Images) ? "default.jpg" : model.Images;
            advice.Category = model.Category;

            _context.SaveChanges();
            return RedirectToAction(nameof(Advice));
        }

        // ✅ GET: Delete
        public IActionResult Delete(int id)
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return RedirectToAction("Login", "Account");

            var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
            if (advice == null)
                return NotFound();

            return View(advice);
        }

        // ✅ POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return RedirectToAction("Login", "Account");

            var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
            if (advice == null)
                return NotFound();

            _context.Advices.Remove(advice);
            _context.SaveChanges();
            return RedirectToAction(nameof(Advice));
        }
    }
}
