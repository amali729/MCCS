using MCCS1.Areas.AdminDashboard.ViewModel;
using MCCS1.Data;
using MCCS1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Areas.AdminDashboard.Controllers
{
    [Area("AdminDashboard")]

    public class DoctorController : Controller
    {
        private readonly MCCS1Context _context;

        public DoctorController(MCCS1Context context)
        {
            _context = context;
        }
        [Area("AdminDashboard")]

        public IActionResult Index()
        {
            return View();
        }
        // GET: Doctor/PersonalAccount
    public IActionResult PersonalAccount()
{
    int? doctorId = HttpContext.Session.GetInt32("DoctorId");
    if (doctorId == null)
        return RedirectToAction("Login", "Account");

    var doctor = _context.Doctors
        .Include(d => d.Users)
        .Include(d => d.TypeOfDoctor)
        .FirstOrDefault(d => d.DoctorId == doctorId);

    if (doctor == null)
        return NotFound();

    var viewModel = new DoctorProfileViewModel
    {
        DoctorId = doctor.DoctorId,
        UsersId = doctor.UsersId,
        Fname = doctor.Users.Fname,
        Mname = doctor.Users.Mname,
        Lname = doctor.Users.Lname,
        Sex = doctor.Users.Sex,
        Age = doctor.Users.Age,
        Images = doctor.Users.Images,
        DateOfBirth = doctor.Users.DateOfBirth,
        Phone = doctor.Users.Phone,
        Email = doctor.Users.Email,
        Street = doctor.Users.Street,
        City = doctor.Users.City,
        Country = doctor.Users.Country,
        TypeOfDoctorId = doctor.TypeOfDoctorId,
        TypeOfDoctorName = doctor.TypeOfDoctor?.TypeOfDoctor1
    };

    // هذه السطر مهم لتفادي الخطأ
    ViewBag.TypeOfDoctors = _context.TypeOfDoctors.ToList();

    return View(viewModel);
}


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult PersonalAccount(DoctorProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.TypeOfDoctors = _context.TypeOfDoctors.ToList(); // مهم جداً هنا أيضاً
                return View(model);
            }

            var doctor = _context.Doctors.Include(d => d.Users).FirstOrDefault(d => d.DoctorId == model.DoctorId);
            if (doctor == null) return NotFound();

            var user = doctor.Users;
            user.Fname = model.Fname;
            user.Mname = model.Mname;
            user.Lname = model.Lname;
            user.Sex = model.Sex;
            user.Age = model.Age;
            user.DateOfBirth = model.DateOfBirth;
            user.Phone = model.Phone;
            user.Email = model.Email;
            user.Street = model.Street;
            user.City = model.City;
            user.Country = model.Country;

            doctor.TypeOfDoctorId = model.TypeOfDoctorId;

            _context.SaveChanges();

            TempData["SuccessMessage"] = "تم تحديث البيانات بنجاح.";
            return RedirectToAction(nameof(PersonalAccount));
        }



        //////////////////////////////Advice


        // GET: Advice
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

        //    // ✅ استثناء النصائح الجديدة جداً (اللي تضاف الآن)
        //    // مثلاً: استبعاد أي نصيحة تم إنشاؤها اليوم فقط
        //    var today = DateOnly.FromDateTime(DateTime.Now);
        //    advices = advices.Where(a => a.Date < today);

        //    ViewBag.TitleSearch = titleSearch;
        //    ViewBag.CategorySearch = categorySearch;

        //    return View(advices.ToList());
        //}



        //// GET: Advice/Create
        //public IActionResult Create()
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account"); // تأكد من اسم الكنترولر

        //    return View();
        //}

        //// POST: Advice/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
       
        //public IActionResult Create(AdviceViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);

        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //    {
        //        return RedirectToAction("Login", "Account");
        //    }

        //    var advice = new Advice
        //    {
        //        Title = model.Title,
        //        Content = model.Content,
        //        Images = model.Images ?? "default.jpg",
        //        Category = model.Category,
        //        DoctorId = doctorId.Value,
        //        Date = DateOnly.FromDateTime(DateTime.Now),
        //        Rating = 0
        //    };

        //    _context.Advices.Add(advice);
        //    _context.SaveChanges();
        //    Console.WriteLine("تم الحفظ بنجاح");


        //    // ✅ سيحفظ في قاعدة البيانات، ولكن لن يظهر مباشرة في قائمة النصائح
        //    return RedirectToAction("Index", "Doctor", new { area = "AdminDashboard" });
        //}


        //// GET: Advice/Edit/5
        //public IActionResult Edit(int id)
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account");

        //    var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
        //    if (advice == null)
        //        return NotFound();

        //    var model = new AdviceViewModel
        //    {
        //        Title = advice.Title,
        //        Content = advice.Content,
        //        Images = advice.Images,
        //        Category = advice.Category
        //    };

        //    return View(model);
        //}

        //// POST: Advice/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public IActionResult Edit(int id, AdviceViewModel model)
        //{
        //    if (!ModelState.IsValid)
        //        return View(model);

        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account");

        //    var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
        //    if (advice == null)
        //        return NotFound();

        //    advice.Title = model.Title;
        //    advice.Content = model.Content;
        //    advice.Images = string.IsNullOrEmpty(model.Images) ? "default.jpg" : model.Images;
        //    advice.Category = model.Category;

        //    _context.SaveChanges();
        //    //return RedirectToAction(nameof(Index));
        //    return RedirectToAction("Index", "Doctor", new { area = "AdminDashboard" });

        //}

        //// GET: Advice/Delete/5
        //public IActionResult Delete(int id)
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account");

        //    var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
        //    if (advice == null)
        //        return NotFound();

        //    return View(advice);
        //}

        //// POST: Advice/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public IActionResult DeleteConfirmed(int id)
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account");

        //    var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == id && a.DoctorId == doctorId);
        //    if (advice == null)
        //        return NotFound();

        //    _context.Advices.Remove(advice);
        //    _context.SaveChanges();
        //    return RedirectToAction(nameof(Index));
        //}


    }
}
