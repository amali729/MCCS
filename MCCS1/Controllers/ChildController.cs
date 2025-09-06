using Microsoft.AspNetCore.Mvc;
using MCCS1.Models;
using MCCS1.Data;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Controllers
{
    public class ChildController : Controller
    {
        private readonly MCCS1Context _context;

        public ChildController(MCCS1Context context)
        {
            _context = context;
        }

        // ✅ عرض فقط أبناء الأم المسجلة
        public async Task<IActionResult> Index()
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null) return RedirectToAction("Login", "Account");

            var children = await _context.Children
                .Where(c => c.MotherId == motherId)
                .ToListAsync();

            return View(children);
        }

        // GET: Child/Create
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Menue()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ChildId,Fname,Mname,Lname,Sex,DateOfBirth")] Child child)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null) return RedirectToAction("Login", "Account");

            child.MotherId = motherId.Value;
            child.Age = CalculateAge(child.DateOfBirth.ToDateTime(TimeOnly.MinValue)); // ✅ حساب العمر تلقائيًا

            if (ModelState.IsValid)
            {
                _context.Add(child);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(child);
        }



        // ✅ التحقق من أن الطفل يخص الأم المسجلة
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var motherId = HttpContext.Session.GetInt32("MotherId");
            var child = await _context.Children
                .FirstOrDefaultAsync(m => m.ChildId == id && m.MotherId == motherId);

            if (child == null) return NotFound();
            return View(child);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var motherId = HttpContext.Session.GetInt32("MotherId");
            var child = await _context.Children
                .FirstOrDefaultAsync(m => m.ChildId == id && m.MotherId == motherId);

            if (child == null) return NotFound();
            return View(child);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("ChildId,Fname,Mname,Lname,Sex,DateOfBirth,MotherId")] Child child)
        {
            if (id != child.ChildId) return NotFound();

            child.Age = CalculateAge(child.DateOfBirth.ToDateTime(TimeOnly.MinValue)); // ✅ تحديث العمر بعد التعديل على تاريخ الميلاد

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(child);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ChildExists(child.ChildId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(child);
        }
        private int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--; // لضبط العمر بدقة حسب اليوم والشهر
            return age;
        }


        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var motherId = HttpContext.Session.GetInt32("MotherId");
            var child = await _context.Children
                .FirstOrDefaultAsync(m => m.ChildId == id && m.MotherId == motherId);

            if (child == null) return NotFound();
            return View(child);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            var child = await _context.Children
                .FirstOrDefaultAsync(m => m.ChildId == id && m.MotherId == motherId);

            if (child == null) return NotFound();

            _context.Children.Remove(child);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ChildExists(int id)
        {
            return _context.Children.Any(e => e.ChildId == id);
        }
    }
}
