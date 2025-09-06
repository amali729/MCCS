using MCCS1.Data;
using MCCS1.Models;
using MCCS1.Services;
using MCCS1.Services;
using MCCS1.ViewModels;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Security.Claims;
namespace MCCS1.Controllers
{
    public class DoctorController : Controller
    {

        private readonly AppointmentService _appointmentService;
        private readonly MCCS1Context _context;
        private const int FixedAdminId = 11;
        private readonly IWebHostEnvironment _hostEnvironment;

 
        public DoctorController(AppointmentService appointmentService, MCCS1Context context, IWebHostEnvironment hostEnvironment)
        {
            _appointmentService = appointmentService;
            _context = context;
            _hostEnvironment = hostEnvironment;
        }


        [HttpPost]
        public async Task<IActionResult> CancelSchedule(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules1s
                .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId);

            if (schedule == null)
            {
                TempData["Error"] = "الموعد غير موجود.";
                return RedirectToAction("ScheduleList");
            }

            // تغيير الحالة إلى غير متاح (إلغاء)
            schedule.IsAvailable = false;
            await _context.SaveChangesAsync();

            TempData["Message"] = "تم إلغاء الموعد بنجاح.";
            return RedirectToAction("ScheduleList");
        }

        public async Task<IActionResult> ScheduleList()
        {
            int doctorId = GetDoctorIdFromSession();
            if (doctorId == 0)
            {
                TempData["Error"] = "لم يتم التعرف على هوية الدكتور. يرجى تسجيل الدخول مرة أخرى.";
                return RedirectToAction("Login", "Account");
            }
            var schedules = await _context.DoctorSchedules1s
                .Where(s => s.DoctorId == doctorId && s.StartTime >= DateTime.Today && s.StartTime <= DateTime.Today.AddDays(7))
                .OrderBy(s => s.StartTime)
                .Select(s => new FlatScheduleViewModel
                {
                    ScheduleId = s.ScheduleId,
                    DoctorId = s.DoctorId,
                    StartTime = s.StartTime,
                    EndTime = s.StartTime.AddHours(1),
                    IsAvailable = s.IsAvailable,
                    // الاحتفاظ بـ ShiftPeriodId كـ int (1: صباح، 2: مساء، 0: غير محدد)
                    ShiftPeriodId = s.StartTime.Hour >= 8 && s.StartTime.Hour < 13 ? 1 :
                                    s.StartTime.Hour >= 16 && s.StartTime.Hour < 22 ? 2 : 0
                })
                .ToListAsync();

            return View(schedules);
        }


        [HttpPost]
        public async Task<IActionResult> ToggleScheduleAvailability(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules1s.FindAsync(scheduleId);
            if (schedule == null)
            {
                TempData["Error"] = "الموعد غير موجود.";
                return RedirectToAction(nameof(ScheduleList));
            }

            // عكس الحالة
            schedule.IsAvailable = !schedule.IsAvailable;

            _context.Update(schedule);
            await _context.SaveChangesAsync();

            TempData["Message"] = schedule.IsAvailable ? "تم تفعيل الموعد." : "تم إلغاء الموعد.";
            return RedirectToAction(nameof(ScheduleList));
        }


        public async Task<IActionResult> ViewSchedule(int doctorId)
        {
            var schedules = await _context.DoctorSchedules1s
                .Include(s => s.ShiftPeriod)
                .Where(s => s.DoctorId == doctorId)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            return View(schedules);
        }

        public IActionResult AddSchedule()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> EditSchedule(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules1s.FindAsync(scheduleId);
            if (schedule == null)
            {
                TempData["Error"] = "الموعد غير موجود.";
                return RedirectToAction(nameof(ScheduleList));
            }

            var model = new EditScheduleViewModel
            {
                ScheduleId = schedule.ScheduleId,
                StartTime = schedule.StartTime,
                IsAvailable = schedule.IsAvailable,
            };

            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> EditSchedule(EditScheduleViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "البيانات غير صالحة.";
                return View(model);
            }

            var schedule = await _context.DoctorSchedules1s.FindAsync(model.ScheduleId);
            if (schedule == null)
            {
                TempData["Error"] = "الموعد غير موجود.";
                return RedirectToAction(nameof(ScheduleList));
            }

            // تحديث التاريخ مع الحفاظ على الوقت الحالي
            schedule.StartTime = new DateTime(
                model.StartTime.Year,
                model.StartTime.Month,
                model.StartTime.Day,
                schedule.StartTime.Hour,
                schedule.StartTime.Minute,
                schedule.StartTime.Second
            );

            schedule.IsAvailable = model.IsAvailable;
            _context.Update(schedule);
            await _context.SaveChangesAsync();

            TempData["Message"] = "تم تعديل الموعد بنجاح.";
            return RedirectToAction(nameof(ScheduleList));
        }

        [HttpPost]
        public async Task<IActionResult> DeleteSchedule(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules1s.FindAsync(scheduleId);
            if (schedule == null)
            {
                TempData["Error"] = "الموعد غير موجود.";
                return RedirectToAction(nameof(ScheduleList));
            }

            _context.DoctorSchedules1s.Remove(schedule);
            await _context.SaveChangesAsync();

            TempData["Message"] = "تم حذف الموعد بنجاح.";
            return RedirectToAction(nameof(ScheduleList));
        }
        private int GetDoctorIdFromSession()
        {
            // نحاول أولاً أخذ DoctorId من الجلسة
            var doctorIdFromSession = HttpContext.Session.GetInt32("DoctorId");

            if (doctorIdFromSession.HasValue && doctorIdFromSession.Value > 0)
            {
                return doctorIdFromSession.Value;
            }

            // إذا لم يكن موجودًا، نحاول أخذه من Claims (كإجراء احتياطي)
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier);
            if (User.Identity.IsAuthenticated && userIdClaim != null)
            {
                var userId = int.Parse(userIdClaim.Value);

                var doctor = _context.Doctors.FirstOrDefault(d => d.UsersId == userId);
                if (doctor != null)
                {
                    // نحدث الجلسة لمرات لاحقة
                    HttpContext.Session.SetInt32("DoctorId", doctor.DoctorId);
                    return doctor.DoctorId;
                }
            }

            return 0; // إذا لم يكن هناك DoctorId صالح
        }

        private int GetCurrentDoctorId()
        {
            // التحقق مما إذا كان المستخدم مصادقًا ولديه المطالبة ClaimTypes.NameIdentifier
            if (User.Identity.IsAuthenticated && User.FindFirst(ClaimTypes.NameIdentifier) != null)
            {
                var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier).Value);
                var doctor = _context.Doctors.FirstOrDefault(d => d.UsersId == userId);
                return doctor?.DoctorId ?? 0; // إرجاع DoctorId أو 0 إذا لم يتم العثور عليه
            }
            return 0; // إذا لم يكن المستخدم مصادقًا أو لم تكن المطالبة موجودة
        }


        //prenatal
        public IActionResult PrenatalMothers(string searchTerm)
        {
            // ✅ 1. جلب DoctorId من الجلسة
            int? doctorId = HttpContext.Session.GetInt32("DoctorId");

            if (doctorId == null)
            {
                return Unauthorized(); // أو Redirect للّوغن إذا لم يكن مسجلاً
            }

            // ✅ 2. تحديد الأمهات الذين لهن سجلات Prenatal مرتبطة بهذا الدكتور
            var query = _context.Mothers
                .Include(m => m.Users)
                .Include(m => m.Prenatals)
                    .ThenInclude(p => p.Doctor)
                .Where(m => m.Prenatals.Any(p => p.DoctorId == doctorId)) // فقط الأمهات لهذا الدكتور
                .AsQueryable();

            // ✅ 3. فلترة بالبحث إن وُجد
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.Trim().ToLower();
                query = query.Where(m =>
                    m.Users.Fname.ToLower().Contains(searchTerm) ||
                    m.Users.Lname.ToLower().Contains(searchTerm) ||
                    m.MotherId.ToString() == searchTerm);
            }

            // ✅ 4. إعداد النتائج للعرض
            var mothers = query.Select(m => new MotherPrenatalViewModel
            {
                MotherId = m.MotherId,
                FullName = m.Users.Fname + " " + m.Users.Lname,
                City = m.Users.City,
                Country = m.Users.Country,
                ProfileImage = string.IsNullOrEmpty(m.Users.Images) ? "images/default-user.jpg" : $"uploads/{m.Users.Images}",
                TypeOfPregnancy = m.Prenatals.FirstOrDefault(p => p.DoctorId == doctorId).TypeOfPregnancy,
                ExpectedDueDate = m.Prenatals.FirstOrDefault(p => p.DoctorId == doctorId).ExpectedDueDate,
                DoctorName = m.Prenatals.FirstOrDefault(p => p.DoctorId == doctorId).Doctor.Users.Fname + " " +
                             m.Prenatals.FirstOrDefault(p => p.DoctorId == doctorId).Doctor.Users.Lname,
                PrenatalId = m.Prenatals.FirstOrDefault(p => p.DoctorId == doctorId).PrenatalId,
                NumberOfInterventions = m.Prenatals.FirstOrDefault(p => p.DoctorId == doctorId).Interventions.Count
            }).ToList();

            ViewBag.CurrentFilter = searchTerm;

            return View(mothers);
        }
        public IActionResult PrenatalsByMother(int motherId, string? searchYear)
        {
            var mother = _context.Mothers
                .Include(m => m.Users)
                .Include(m => m.Prenatals)
                    .ThenInclude(p => p.Doctor)
                    .ThenInclude(d => d.Users)
                .FirstOrDefault(m => m.MotherId == motherId);

            if (mother == null)
                return NotFound();

            var prenatalQuery = mother.Prenatals.AsEnumerable(); // للمعالجة في الذاكرة

            if (!string.IsNullOrWhiteSpace(searchYear) && int.TryParse(searchYear, out int year))
            {
                prenatalQuery = prenatalQuery.Where(p =>
                {
                    DateTime date;
                    bool validDate = DateTime.TryParse(p.ExpectedDueDate, out date);
                    return validDate && date.Year == year;
                });
                ViewBag.CurrentFilter = searchYear;
            }

            var prenatalList = prenatalQuery.Select(p => new PrenatalSummaryViewModel
            {
                PrenatalId = p.PrenatalId,
                TypeOfPregnancy = p.TypeOfPregnancy,
                ExpectedDueDate = p.ExpectedDueDate,
                NumberOfVisits = p.PrenatalVisits.Count,
            }).ToList();

            var viewModel = new PrenatalListForMotherViewModel
            {
                MotherId = mother.MotherId,
                MotherName = mother.Users.Fname + " " + mother.Users.Lname,
                Prenatals = prenatalList
            };

            return View(viewModel);
        }

        public IActionResult SelectMotherForPrenatal()
        {
            var mothersWithoutPrenatal = _context.Mothers
                .Include(m => m.Users)
                .Where(m => !m.Prenatals.Any())
                .Select(m => new MotherSelectViewModel
                {
                    MotherId = m.MotherId,
                    FullName = m.Users.Fname + " " + m.Users.Lname,
                    City = m.Users.City,
                    Country = m.Users.Country,
                    ProfileImage = m.Users.Images ?? "default.png"
                })
                .ToList();

            return View(mothersWithoutPrenatal);
        }
        public IActionResult SelectMother(string searchTerm)
        {
            int? doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
            {
                return RedirectToAction("Login", "Account");
            }

            var query = _context.Mothers
                .Include(m => m.Users)
                .Include(m => m.Prenatals)
                .Where(m => m.Prenatals.Any(p => p.DoctorId == doctorId)) // فقط الأمهات الذين لديهم سجلات متابعة من الطبيب الحالي
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(m =>
                    m.Users.Fname.Contains(searchTerm) ||
                    m.Users.Mname.Contains(searchTerm) ||
                    m.Users.Lname.Contains(searchTerm));
            }

            var mothers = query
                .Select(m => new MotherCardViewModel
                {
                    MotherId = m.MotherId,
                    FullName = m.Users.Fname + " " + m.Users.Mname + " " + m.Users.Lname,
                    Age = m.Users.Age,
                    HealthProfileId = m.HealthProfileId,
                    PrenatalCount = m.Prenatals.Count(p => p.DoctorId == doctorId) // فقط عدد المتابعات مع هذا الطبيب
                })
                .ToList();

            return View(mothers);
        }

        public IActionResult CreatePrenatal(int motherId)
        {
            var mother = _context.Mothers
                .Include(m => m.Users)
                .FirstOrDefault(m => m.MotherId == motherId);

            if (mother == null) return NotFound();

            var interventions = _context.Interventions
                .Select(i => new InterventionItem
                {
                    Id = i.InterventionsId,
                    Reason = i.Reason,
                    IsSelected = false
                }).ToList();

            var viewModel = new CreatePrenatalViewModel
            {
                MotherId = mother.MotherId,
                HealthProfileId = mother.HealthProfileId,
                MotherFullName = $"{mother.Users.Fname} {mother.Users.Mname} {mother.Users.Lname}",
                // لا ترسل قائمة الأطباء الآن
                AvailableInterventions = interventions
            };

            return View(viewModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreatePrenatal(CreatePrenatalViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // الحصول على DoctorId من الجلسة
            int? doctorId = HttpContext.Session.GetInt32("DoctorId");

            if (doctorId == null)
            {
                ModelState.AddModelError("", "لم يتم التعرف على الطبيب المتابع من الجلسة. يرجى تسجيل الدخول.");
                return View(model);
            }

            var prenatal = new Prenatal
            {
                MotherId = model.MotherId,
                HealthProfileId = model.HealthProfileId,
                TypeOfPregnancy = model.TypeOfPregnancy,
                ExpectedDueDate = model.ExpectedDueDate,
                DoctorId = doctorId.Value,
                Nots = model.interventionNotes // ✅ إضافة الملاحظات
            };

            _context.Prenatals.Add(prenatal);
            _context.SaveChanges();

            return RedirectToAction("SelectMother");
        }

        //postnatal 
        public IActionResult PostnatalMothers(string search)
        {
            var query = _context.Births
                .Include(b => b.Mother)
                .AsQueryable();

            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(b =>
                    b.Mother.Users.Fname.Contains(search) ||
                    b.Mother.Users.Mname.Contains(search) ||
                    b.Mother.Users.Lname.Contains(search) ||
                    b.MotherId.ToString().Contains(search));
            }

            var mothersWithBirths = query
                .GroupBy(b => b.MotherId)
                .Select(group => new PostnatalMotherCardViewModel
                {
                    MotherId = group.Key,
                    MotherFName = group.First().Mother.Users.Fname,
                    MotherMName = group.First().Mother.Users.Mname,
                    MotherLName = group.First().Mother.Users.Lname,
                    NumberOfBirths = group.Count()
                }).ToList();

            ViewBag.SearchQuery = search;
            return View(mothersWithBirths);
        }
    
        public IActionResult MothersWithoutBirths(string? search)
        {
            var mothersQuery = _context.Mothers.Include(m => m.Users).AsQueryable(); // ✅ هذا يحل الخطأ

            if (!string.IsNullOrEmpty(search))
            {
                mothersQuery = mothersQuery.Where(m =>
                    m.Users.Fname.Contains(search) ||
                    m.Users.Lname.Contains(search) ||
                    m.MotherId.ToString().Contains(search));
            }

            var viewModel = mothersQuery.Select(m => new PostnatalMotherCardViewModel
            {
                MotherId = m.MotherId,
                MotherFName = m.Users.Fname,
                MotherMName = m.Users.Mname,
                MotherLName = m.Users.Lname,
                NumberOfBirths = _context.Births.Count(b => b.MotherId == m.MotherId)
            }).ToList();

            ViewBag.SearchQuery = search;
            return View(viewModel);
        }

        public IActionResult ViewBirths(int motherId)
        {
            var births = _context.Births
                .Where(b => b.MotherId == motherId)
                .Select(b => new MotherBirthViewModel
                {
                    BirthId = b.BirthId,
                    DeliveryDate = b.DateOfBirth.ToDateTime(TimeOnly.MinValue),
                    NumberOfNewborns = _context.Newborns.Count(n => n.BirthId == b.BirthId)
                })
                .ToList();

            ViewBag.MotherName = _context.Mothers
                .Where(m => m.MotherId == motherId)
                .Select(m => m.Users.Fname)
                .FirstOrDefault();

            return View(births);
        }

        public IActionResult BirthDetails(int birthId)
        {
            var birth = _context.Births
                .Include(b => b.Newborns)
                .Include(b => b.PostnatalVisits)
                    .ThenInclude(pv => pv.Interventions)
                .Include(b => b.PostnatalVisits)
                    .ThenInclude(pv => pv.Complications)
                .FirstOrDefault(b => b.BirthId == birthId);

            if (birth == null)
                return NotFound();

            var viewModel = new BirthDetailsViewModel
            {
                BirthId = birth.BirthId,
                TypeOfBirth = birth.TypeOfBirth,
                FolicAcid = birth.FolicAcid,
                Result = birth.Result,
                PlaceOfBirth = birth.PlaceOfBirth,
                DateOfBirth = birth.DateOfBirth.ToDateTime(TimeOnly.MinValue),

                Newborns = birth.Newborns.Select(nb => new NewbornDto
                {
                    NumberOfBirths = nb.NumberOfBirths,
                    AgeAtBirth = nb.AgeAtBirth,
                    Weights = nb.Weights,
                    Height = nb.Height,
                    BirthResult = nb.BirthResult,
                    Nutrition = nb.Nutrition
                }).ToList(),

                PostnatalVisits = birth.PostnatalVisits.Select(v => new PostnatalVisitDto
                {
                    PostnatalVisitsId = v.PostnatalVisitsId,
                    CurrentDates = v.CurrentDates.ToDateTime(TimeOnly.MinValue),
                    PreviousVisits = v.PreviousVisits,
                    Muac = v.Muac,
                    Hemoglobin = v.Hemoglobin,
                    complicationNotes = v.ComplicationNotes,
                    interventionNotes = v.IntervetionNotes,
                    Interventions = v.Interventions.Select(i => i.Reason).ToList(),
                    Complications = v.Complications.Select(c => c.Reason).ToList()
                }).ToList()
            };

            return View(viewModel);
        }

        //Get
        public IActionResult CreateBirth(int motherId)
        {
            // القيم ثابتة مستخرجة من قيود CHECK
            var typeOfBirthValues = new List<string> { "قيصري", "طبيعي" };
            var birthResultValues = new List<string> { "إحالة", "حي", "ميت" };
            var newbornBirthResultValues = new List<string> { "إحالة", "ميت", "حي" };
            var newbornNutritionValues = new List<string> { "مختلط", "تغذية صناعية", "رضاعة طبيعية خالصة" };

            var viewModel = new CreateBirthViewModel
            {
                MotherId = motherId,
                DateOfBirth = DateTime.Today,
                CurrentDates = DateTime.Today,
                AvailableComplications = _context.Complications.ToList(),
                AvailableInterventions = _context.Interventions.ToList(),

                // يمكنك اضافة خصائص جديدة للـ ViewModel تحمل هذه القيم، مثلا:
                TypeOfBirthOptions = typeOfBirthValues,
                ResultOptions = birthResultValues,
                NewbornBirthResultOptions = newbornBirthResultValues,
                NewbornNutritionOptions = newbornNutritionValues,

                // إضافة طفل جديد فارغ
                Newborns = new List<NewbornInputModel> { new NewbornInputModel() }
            };

            return View(viewModel);
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateBirth(CreateBirthViewModel model)
        {
           if (!ModelState.IsValid)
{
    var errors = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage).ToList();
    TempData["ModelErrors"] = string.Join(" | ", errors); // مؤقت لعرض الأخطاء

    model.AvailableComplications = _context.Complications.ToList();
    model.AvailableInterventions = _context.Interventions.ToList();
    return View(model);
}


            var birth = new Birth
            {
                TypeOfBirth = model.TypeOfBirth,
                FolicAcid = model.FolicAcid,
                Result = model.Result,
                PlaceOfBirth = model.PlaceOfBirth,
                DateOfBirth = DateOnly.FromDateTime(model.DateOfBirth),
                MotherId = model.MotherId,
                HealthProfileId = _context.Mothers
                    .Where(m => m.MotherId == model.MotherId)
                    .Select(m => m.HealthProfileId).FirstOrDefault()
            };

            _context.Births.Add(birth);
            _context.SaveChanges();

            // Add newborns
            int birthOrder = 1; // نبدأ من 1 وليس صفر
            foreach (var newbornModel in model.Newborns)
            {
                var newborn = new Newborn
                {
                    NumberOfBirths = birthOrder++, // ← نحسب الترتيب تلقائيًا
                    AgeAtBirth = newbornModel.AgeAtBirth,
                    Weights = newbornModel.Weights,
                    Height = newbornModel.Height,
                    BirthResult = newbornModel.BirthResult,
                    Nutrition = newbornModel.Nutrition,
                    BirthId = birth.BirthId
                };
                _context.Newborns.Add(newborn);
            }

            // Add postnatal visit
            // احسب عدد الزيارات السابقة من نفس الأم
            int previousVisitsCount = _context.PostnatalVisits
                .Where(p => p.Birth.MotherId == model.MotherId)
                .Count();

            var postnatal = new PostnatalVisit
            {
                PreviousVisits = previousVisitsCount, // ← العدد الحالي
                CurrentDates = DateOnly.FromDateTime(model.CurrentDates),
                Muac = model.Muac,
                Hemoglobin = model.Hemoglobin,
                BirthId = birth.BirthId
            };


            _context.PostnatalVisits.Add(postnatal);
            _context.SaveChanges(); // Save to get PostnatalVisitId

            // إضافة الملاحظات مباشرةً من المستخدم
            postnatal.ComplicationNotes = model.complicationNotes;
            postnatal.IntervetionNotes = model.interventionNotes;


            _context.SaveChanges();


            // Update mother's birth count
            var mother = _context.Mothers.Find(model.MotherId);
            if (mother != null)
                mother.NumberOfBirths++;

            _context.SaveChanges();

            return RedirectToAction("ViewBirths", new { motherId = model.MotherId });
        }
        public IActionResult PostnatalCard(int healthProfileId)
        {
            var birth = _context.Births
                .Include(b => b.Newborns)
                .Include(b => b.PostnatalVisits)
                    .ThenInclude(v => v.Complications)
                .Include(b => b.PostnatalVisits)
                    .ThenInclude(v => v.Interventions)
                .FirstOrDefault(b => b.HealthProfileId == healthProfileId);

            var viewModel = new PostnatalCardViewModel();

            if (birth != null)
            {
                viewModel.Birth = birth;
                viewModel.Newborns = birth.Newborns.ToList();
                viewModel.PostnatalVisits = birth.PostnatalVisits.ToList();
            }

            return View(viewModel);
        }

        [HttpGet]
        public IActionResult AddPostnatalVisit(int birthId)
        {
            var birth = _context.Births
                .Include(b => b.Mother)
                .ThenInclude(m => m.Users)
                .FirstOrDefault(b => b.BirthId == birthId);

            if (birth == null) return NotFound();

            var viewModel = new CreatePostnatalVisitViewModel
            {
                BirthId = birth.BirthId,
                MotherName = birth.Mother.Users.Fname,
                VisitDate = DateTime.Now,
                ComplicationsList = _context.Complications.ToList(),
                InterventionsList = _context.Interventions.ToList(),
                ExistingPostnatalVisits = _context.PostnatalVisits
                    .Where(v => v.BirthId == birth.BirthId)
                    .ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddPostnatalVisit(CreatePostnatalVisitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.ComplicationsList = _context.Complications.ToList();
                model.InterventionsList = _context.Interventions.ToList();
                return View(model);
            }

            var visit = new PostnatalVisit
            {
                BirthId = model.BirthId,
                CurrentDates =  DateOnly.FromDateTime(model.VisitDate),
                Muac = model.MUAC,
                Hemoglobin = model.Hemoglobin,
                PreviousVisits = _context.PostnatalVisits.Count(v => v.BirthId == model.BirthId),
                ComplicationNotes = model.complicationNotes,
                IntervetionNotes = model.interventionNotes,
            };

            _context.PostnatalVisits.Add(visit);
            _context.SaveChanges();

            // Link complications
            if (model.SelectedComplicationIds != null)
            {
                foreach (var compId in model.SelectedComplicationIds)
                {
                    var comp = _context.Complications.FirstOrDefault(c => c.ComplicationsId == compId);
                    if (comp != null)
                    {
                        comp.PostnatalVisitsId = visit.PostnatalVisitsId;
                    }
                }
            }

            // Link interventions
            if (model.SelectedInterventionIds != null)
            {
                foreach (var intvId in model.SelectedInterventionIds)
                {
                    var intv = _context.Interventions.FirstOrDefault(i => i.InterventionsId == intvId);
                    if (intv != null)
                    {
                        intv.PostnatalVisitsId = visit.PostnatalVisitsId;
                    }
                }
            }

            _context.SaveChanges();

            return RedirectToAction("BirthDetails", new { birthId = model.BirthId });
        }
        // GET  ▸  /Postnatal/Edit/{id}
        [HttpGet]
        public IActionResult EditPostnatalVisit(int id)
        {
            var visit = _context.PostnatalVisits
                .Include(v => v.Birth)
                    .ThenInclude(b => b.Mother)
                        .ThenInclude(m => m.Users)
                .Include(v => v.Complications)     // ← FK pattern
                .Include(v => v.Interventions)
                .FirstOrDefault(v => v.PostnatalVisitsId == id);

            if (visit == null) return NotFound();

            var vm = new CreatePostnatalVisitViewModel
            {
                PostnatalVisitsId = visit.PostnatalVisitsId,
                BirthId = visit.BirthId,
                MotherName = visit.Birth.Mother.Users.Fname,
                VisitDate = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
                PreviousVisits = visit.PreviousVisits,
                MUAC = visit.Muac,
                Hemoglobin = visit.Hemoglobin,
                complicationNotes = visit.ComplicationNotes,
                interventionNotes = visit.IntervetionNotes,

                /* pre-check the boxes that are already linked */
                SelectedComplicationIds = visit.Complications
                                           .Select(c => c.ComplicationsId)
                                           .ToList(),
                SelectedInterventionIds = visit.Interventions
                                           .Select(i => i.InterventionsId)
                                           .ToList(),

                /* lists for the check-boxes */
                ComplicationsList = _context.Complications.ToList(),
                InterventionsList = _context.Interventions.ToList()
            };

            return View(vm);
        }

        // POST ▸  /Postnatal/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditPostnatalVisit(CreatePostnatalVisitViewModel model)
        {
            if (!ModelState.IsValid)
            {
                // refill lists so the view can re-render
                model.ComplicationsList = _context.Complications.ToList();
                model.InterventionsList = _context.Interventions.ToList();
                return View(model);
            }

            var visit = _context.PostnatalVisits
                .Include(v => v.Complications)
                .Include(v => v.Interventions)
                .FirstOrDefault(v => v.PostnatalVisitsId == model.PostnatalVisitsId);

            if (visit == null) return NotFound();

            /* ─── update scalar fields ─────────────────────────────── */
            visit.CurrentDates = DateOnly.FromDateTime(model.VisitDate);
            visit.PreviousVisits = _context.PostnatalVisits
                .Where(v => v.BirthId == model.BirthId && v.PostnatalVisitsId != model.PostnatalVisitsId)
                .Count();
            visit.Muac = model.MUAC;
            visit.Hemoglobin = model.Hemoglobin;
            visit.ComplicationNotes = model.complicationNotes;
            visit.IntervetionNotes = model.interventionNotes;


            /* ─── 1. clear existing links ──────────────────────────── */
            foreach (var c in visit.Complications) c.PostnatalVisitsId = 0;
            foreach (var i in visit.Interventions) i.PostnatalVisitsId = 0;

            /* ─── 2. attach the newly selected ones ───────────────── */
            if (model.SelectedComplicationIds != null)
            {
                foreach (int id in model.SelectedComplicationIds)
                {
                    var comp = _context.Complications.FirstOrDefault(c => c.ComplicationsId == id);
                    if (comp != null) comp.PostnatalVisitsId = visit.PostnatalVisitsId;
                }
            }

            if (model.SelectedInterventionIds != null)
            {
                foreach (int id in model.SelectedInterventionIds)
                {
                    var intv = _context.Interventions.FirstOrDefault(i => i.InterventionsId == id);
                    if (intv != null) intv.PostnatalVisitsId = visit.PostnatalVisitsId;
                }
            }

            _context.SaveChanges();
            return RedirectToAction("BirthDetails", new { birthId = model.BirthId });
        }


        //vaccenation section 

        // 1. List Mothers With Children
        public IActionResult MothersWithChildren(string search)
        {
            var query = _context.Mothers
                .Include(m => m.Users)
                .Include(m => m.Children)
                .Where(m => m.Children.Any());

            if (!string.IsNullOrEmpty(search))
            {
                search = search.Trim().ToLower();
                query = query.Where(m => (m.Users.Fname + " " + m.Users.Lname).ToLower().Contains(search));
            }

            var mothers = query
                .Select(m => new MotherWithChildrenViewModel
                {
                    MotherId = m.MotherId,
                    FullName = m.Users.Fname + " " + m.Users.Lname,
                    NumberOfChildren = m.Children.Count,
                    Children = m.Children.Select(c => new ChildSummaryViewModel
                    {
                        ChildId = c.ChildId,
                        FullName = c.Fname + " " + c.Lname,
                        Age = c.Age ?? 0
                    }).ToList()
                })
                .ToList();

            ViewData["Search"] = search;

            return View(mothers);
        }


        // 2. List Children for One Mother
        public IActionResult ChildrenByMother(int motherId)
        {
            var children = _context.Children
                .Where(c => c.MotherId == motherId)
                .Select(c => new ChildCardViewModel
                {
                    ChildId = c.ChildId,
                    FullName = $"{c.Fname} {c.Mname} {c.Lname}",
                    Age = c.Age ?? 0
                }).ToList();

            return View(children);
        }

        // 3. Form to Add Vaccination Card for One Child
        public IActionResult AddVaccination(int childId)
        {
            var child = _context.Children
                .Include(c => c.Mother)
                .ThenInclude(m => m.HealthProfile)
                .FirstOrDefault(c => c.ChildId == childId);

            if (child == null || child.Mother == null)
                return NotFound();

            var vaccinationHistory = _context.VaccinationCart1s
                .Include(v => v.Vaccines)
                .Include(v => v.Doctor)
                .ThenInclude(d => d.Users)
                .Include(v => v.Vaccines.Dose1s) // Include Dose1s related to the Vaccine
                .Where(v => v.ChildId == childId)
                .ToList();

            var viewModel = new VaccinationFormViewModel
            {
                ChildId = child.ChildId,
                ChildName = child.Fname + " " + child.Lname,
                HealthProfileId = child.Mother.HealthProfileId,
                VaccinesList = _context.Vaccines1s
                    .Select(v => new SelectListItem
                    {
                        Value = v.VaccinesId.ToString(),
                        Text = v.VaccinesName
                    }).ToList(),

                DoctorsList = _context.Doctors
                    .Include(d => d.Users)
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorId.ToString(),
                        Text = d.Users.Fname + " " + d.Users.Lname
                    }).ToList(),

                VaccinationHistory = vaccinationHistory
            };
            var doseNames = new List<SelectListItem>
{
    new("الجرعة الأولى", "الجرعة الأولى"),
    new("الجرعة الثانية", "الجرعة الثانية"),
    new("الجرعة الثالثة", "الجرعة الثالثة"),
    new("الجرعة التذكيرية", "الجرعة التذكيرية")
};

            viewModel.DoseNamesList = doseNames;

            return View(viewModel);
        }


        [HttpPost]
        public IActionResult AddVaccination(VaccinationFormViewModel model)
        {
            if (!ModelState.IsValid)
            {
                model.VaccinesList = _context.Vaccines1s
                    .Select(v => new SelectListItem
                    {
                        Value = v.VaccinesId.ToString(),
                        Text = v.VaccinesName
                    }).ToList();

                model.DoctorsList = _context.Doctors
                    .Include(d => d.Users)
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorId.ToString(),
                        Text = d.Users.Fname + " " + d.Users.Lname
                    }).ToList();

                model.VaccinationHistory = _context.VaccinationCart1s
                    .Include(v => v.Vaccines)
                    .Include(v => v.Doctor).ThenInclude(d => d.Users)
                    .Where(v => v.ChildId == model.ChildId)
                    .ToList();

                return View(model);
            }

            var vaccination = new VaccinationCart1
            {
                ChildId = model.ChildId,
                HealthProfileId = model.HealthProfileId,
                VaccinesId = model.SelectedVaccineId,
                DoctorId = model.SelectedDoctorId,
                Notes = model.Notes
            };

            _context.VaccinationCart1s.Add(vaccination);
            _context.SaveChanges();

            // Create the dose entry
            var dose = new Dose1
            {
                DateOfBack = model.DateOfBack,
                DateOfDose = model.DateOfDose,
                NameOfDose = model.SelectedDoseName,
                VaccinesId = model.SelectedVaccineId
            };

            _context.Dose1s.Add(dose);
            _context.SaveChanges();

            return RedirectToAction("MothersWithChildren");
        }


        // GET: Vaccination/Create
        public IActionResult Create()
        {
            var vm = new CreateVaccinationCart1ViewModel
            {
                ChildrenList = _context.Children
                    .Select(c => new SelectListItem { Value = c.ChildId.ToString(), Text = c.Fname + " " + c.Lname })
                    .ToList(),

                VaccinesList = _context.Vaccines1s
                    .Select(v => new SelectListItem { Value = v.VaccinesId.ToString(), Text = v.VaccinesName })
                    .ToList(),

                DoctorsList = _context.Doctors
                    .Select(d => new SelectListItem { Value = d.DoctorId.ToString(), Text = d.Users.Fname + " " + d.Users.Lname })
                    .ToList(),

                DosesList = _context.Dose1s
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoseId.ToString(),
                        Text = d.NameOfDose + " (" + d.DateOfDose.ToShortDateString() + ")"
                    }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        public IActionResult Create(CreateVaccinationCart1ViewModel vm)
        {
            if (ModelState.IsValid)
            {
                var record = new VaccinationCart1
                {
                    ChildId = vm.ChildId,
                    VaccinesId = vm.VaccinesId,
                    DoctorId = vm.DoctorId,
                    HealthProfileId = vm.HealthProfileId,
                    NameOfFacility = vm.NameOfFacility,
                    Notes = vm.Notes
                };

                _context.VaccinationCart1s.Add(record);
                _context.SaveChanges();



                return RedirectToAction("Index");
            }

            // If invalid, repopulate dropdowns
            vm.ChildrenList = _context.Children
                .Select(c => new SelectListItem { Value = c.ChildId.ToString(), Text = c.Fname + " " + c.Lname }).ToList();

            vm.VaccinesList = _context.Vaccines1s
                .Select(v => new SelectListItem { Value = v.VaccinesId.ToString(), Text = v.VaccinesName }).ToList();

            vm.DoctorsList = _context.Doctors
                .Select(d => new SelectListItem { Value = d.DoctorId.ToString(), Text = d.Users.Fname + " " + d.Users.Lname }).ToList();

            vm.DosesList = _context.Dose1s
                .Select(d => new SelectListItem
                {
                    Value = d.DoseId.ToString(),
                    Text = d.NameOfDose + " (" + d.DateOfDose.ToShortDateString() + ")"
                }).ToList();

            return View(vm);
        }


        public IActionResult VaccinationMothers()
        {
            // Same logic for vaccination mothers
            return View();
        }

        public IActionResult PrenatalDetails(int motherId)
        {
            // Will implement this page next
            return View();
        }




        public IActionResult ControlPannel()
        {
            return View();
        }
        public IActionResult ControlVaccPannel()
        {
            return View();
        }

        public IActionResult DoctorCards()
        {
            return View();
        }

        public IActionResult VaccCards()
        {
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Account", "Login"); // أو أي وجهة أخرى
        }

        public IActionResult VaccinationHistory(int childId)
        {
       
            var child = _context.Children
                .Include(c => c.Mother)
                .ThenInclude(m => m.HealthProfile)
                .FirstOrDefault(c => c.ChildId == childId);

            if (child == null || child.Mother == null)
                return NotFound();

            var vaccinationHistory = _context.VaccinationCart1s
                .Include(v => v.Vaccines)
                .Include(v => v.Doctor).ThenInclude(d => d.Users)
                .Include(v => v.Vaccines.Dose1s)
                .Where(v => v.ChildId == childId)
                .ToList();

            var model = new VaccinationFormViewModel
            {
                ChildId = child.ChildId,
                ChildName = child.Fname + " " + child.Lname,
                VaccinationHistory = vaccinationHistory
            };

            return View("VaccinationHistory", model);
        

    }
        public IActionResult VaccinationSchedule()
        {
            var viewModel = _context.AgeOfCategories
                .Include(age => age.Vaccines)
                    .ThenInclude(v => v.Dose1s)
                .Select(age => new VaccinationScheduleViewModel
                {
                    AgeOfCategoryName = age.Name,
                    Vaccines = age.Vaccines.Select(v => new VaccineWithDoses
                    {
                        VaccineName = v.VaccinesName,
                        Doses = v.Dose1s
                            .OrderBy(d => d.DoseId)
                            .Select(d => d.NameOfDose)
                            .ToList()
                    }).ToList()
                }).ToList();


            return View(viewModel);
        }

        // عرض صفحة الحساب الشخصي
        public async Task<IActionResult> DoctorAccount()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var doctor = await _context.Doctors
                .Include(d => d.Users)
                .Include(d => d.TypeOfDoctor)
                .FirstOrDefaultAsync(d => d.UsersId == userId.Value);

            if (doctor == null)
                return NotFound();

            var vm = new DoctorAccountViewModel
            {
                UsersId = doctor.Users.UsersId,
                FullName = $"{doctor.Users.Fname} {doctor.Users.Mname} {doctor.Users.Lname}",
                Sex = doctor.Users.Sex,
                Age = doctor.Users.Age,
                DateOfBirth = doctor.Users.DateOfBirth,
                Phone = doctor.Users.Phone.ToString(),
                Email = doctor.Users.Email,
                Street = doctor.Users.Street,
                City = doctor.Users.City,
                Country = doctor.Users.Country,
                ImageUrl = doctor.Users.Images,
                DoctorId = doctor.DoctorId,
                DoctorType = doctor.TypeOfDoctor.TypeOfDoctor1
            };

            return View(vm);
        }

        // عرض نموذج التعديل
        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var doctor = await _context.Doctors
                .Include(d => d.Users)
                .FirstOrDefaultAsync(d => d.Users.UsersId == userId.Value);

            if (doctor == null)
                return NotFound();

            var vm = new EditDoctorProfileViewModel
            {
                DoctorId = doctor.DoctorId,
                UsersId = doctor.UsersId,
                Fname = doctor.Users.Fname,
                Mname = doctor.Users.Mname,
                Lname = doctor.Users.Lname,
                Sex = doctor.Users.Sex,
                Age = doctor.Users.Age,
                DateOfBirth = doctor.Users.DateOfBirth,
                Phone = doctor.Users.Phone,
                Email = doctor.Users.Email,
                Street = doctor.Users.Street,
                City = doctor.Users.City,
                Country = doctor.Users.Country,
                TypeOfDoctorId = doctor.TypeOfDoctorId
            };

            return View(vm);
        }

        // حفظ التعديلات
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditDoctorProfileViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            var doctor = await _context.Doctors
                .Include(d => d.Users)
                .FirstOrDefaultAsync(d => d.DoctorId == vm.DoctorId);

            if (doctor == null)
                return NotFound();

            // تحديث بيانات المستخدم
            doctor.Users.Fname = vm.Fname;
            doctor.Users.Mname = vm.Mname;
            doctor.Users.Lname = vm.Lname;
            doctor.Users.Sex = vm.Sex;
            doctor.Users.Age = vm.Age;
            doctor.Users.DateOfBirth = vm.DateOfBirth;
            doctor.Users.Phone = vm.Phone;
            doctor.Users.Email = vm.Email;
            doctor.Users.Street = vm.Street;
            doctor.Users.City = vm.City;
            doctor.Users.Country = vm.Country;

            // تحديث تخصص الطبيب
            doctor.TypeOfDoctorId = vm.TypeOfDoctorId;

            await _context.SaveChangesAsync();

            return RedirectToAction("DoctorAccount");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var vm = new ChangePasswordViewModel
            {
                UsersId = userId.Value
            };
            return View(vm); // يعرض View الخاص بتغيير كلمة مرور الطبيب
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FindAsync(model.UsersId);
            if (user == null)
                return NotFound();

            user.Password = new PasswordHasher<User>()
                                .HashPassword(user, model.NewPassword);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح.";
            return RedirectToAction("DoctorAccount");
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeletePostnatalVisit(int postnatalVisitId, int birthId)
        {
            var visit = _context.PostnatalVisits

                .FirstOrDefault(v => v.PostnatalVisitsId == postnatalVisitId);

            if (visit == null) return NotFound();



            _context.PostnatalVisits.Remove(visit);
            _context.SaveChanges();

            return RedirectToAction("BirthDetails", new { birthId });
        }


        [HttpGet]
        public IActionResult HealthStatisticsReport()
        {
            var vm = new HealthStatisticsReportViewModel
            {
                StartDate = DateTime.Today.AddMonths(-1),
                EndDate = DateTime.Today
            };

            CalculateStatistics(vm, vm.StartDate, vm.EndDate);
            return View(vm);
        }

        [HttpPost]
        public IActionResult HealthStatisticsReport(HealthStatisticsReportViewModel model)
        {
            CalculateStatistics(model, model.StartDate, model.EndDate);
            return View(model);
        }
        private void CalculateStatistics(
     HealthStatisticsReportViewModel vm,
     DateTime? startDate,
     DateTime? endDate)
        {
            int doctorId = GetDoctorIdFromSession();
            if (doctorId == 0)
            {
                // المستخدم ليس طبيبًا أو لم يتم تسجيل دخوله
                vm.DoctorStats = new List<DoctorPatientStats>();
                return;
            }

            // تحويل التواريخ إلى DateOnly
            DateOnly? startDateOnly = startDate.HasValue ? DateOnly.FromDateTime(startDate.Value) : null;
            DateOnly? endDateOnly = endDate.HasValue ? DateOnly.FromDateTime(endDate.Value) : null;

            // استعلامات الزيارات مع Include للعلاقات
            var prenatalQuery = _context.PrenatalVisits
                .Include(pv => pv.Prenatal)
                .Where(v => v.Prenatal.DoctorId == doctorId);

            var postnatalQuery = _context.PostnatalVisits
                .Include(pv => pv.Birth)
                .Where(v => v.Birth.DoctorId == doctorId);

            var vaccinationQuery = _context.VaccinationCart1s
                .Where(v => v.DoctorId == doctorId);

            // تطبيق التصفية بالتواريخ إن وجدت
            if (startDateOnly.HasValue)
            {
                prenatalQuery = prenatalQuery.Where(v => v.CurrentDates >= startDateOnly.Value);
                postnatalQuery = postnatalQuery.Where(v => v.CurrentDates >= startDateOnly.Value);
                vaccinationQuery = vaccinationQuery.Where(v => v.DateOfVaccination >= startDateOnly.Value);
            }

            if (endDateOnly.HasValue)
            {
                prenatalQuery = prenatalQuery.Where(v => v.CurrentDates <= endDateOnly.Value);
                postnatalQuery = postnatalQuery.Where(v => v.CurrentDates <= endDateOnly.Value);
                vaccinationQuery = vaccinationQuery.Where(v => v.DateOfVaccination <= endDateOnly.Value);
            }

            // إحصائيات الزيارات
            vm.TotalPrenatalVisits = prenatalQuery.Count();
            vm.TotalPostnatalVisits = postnatalQuery.Count();
            vm.TotalVaccinations = vaccinationQuery.Count();

            // حساب عدد الأمهات باستخدام علاقات واضحة
            var prenatalMotherIds = prenatalQuery
                .Select(p => p.Prenatal.MotherId)
                .Distinct();

            var postnatalMotherIds = postnatalQuery
                .Select(p => p.Birth.MotherId)
                .Distinct();

            var allMotherIds = prenatalMotherIds
                .Union(postnatalMotherIds)
                .Distinct();

            vm.TotalMothers = allMotherIds.Count();

            // حساب عدد الأطفال
            var childIds = vaccinationQuery
                .Select(v => v.ChildId)
                .Distinct();

            vm.TotalChildren = childIds.Count();

            // إجمالي المرضى
            vm.TotalPatients = vm.TotalMothers + vm.TotalChildren;

            // تعبئة DoctorStats للطبيب الحالي فقط
            var doctor = _context.Doctors
                .Include(d => d.Users)
                .Include(d => d.TypeOfDoctor)
                .FirstOrDefault(d => d.DoctorId == doctorId);

            if (doctor != null)
            {
                var stats = new DoctorPatientStats
                {
                    DoctorName = $"{doctor.Users.Fname} {doctor.Users.Mname} {doctor.Users.Lname}",
                    Specialization = doctor.TypeOfDoctor?.TypeOfDoctor1 ?? "غير محدد",
                    PrenatalPatients = vm.TotalPrenatalVisits,
                    PostnatalPatients = vm.TotalPostnatalVisits,
                    VaccinatedChildren = vm.TotalVaccinations
                };
                vm.DoctorStats = new List<DoctorPatientStats> { stats };
            }
        }


        [HttpGet]
        public IActionResult ExportHealthStatisticsToPdf(DateTime? startDate, DateTime? endDate, string reportName)
        {
            string doctorName = "غير معروف";
            int doctorId = GetDoctorIdFromSession();  // استخدمي الدالة الموجودة لديك

            var doctor = _context.Doctors
                .Include(d => d.Users)
                .FirstOrDefault(d => d.DoctorId == doctorId);

            if (doctor != null && doctor.Users != null)
            {
                var fullName = $"{doctor.Users.Fname} {doctor.Users.Mname} {doctor.Users.Lname}".Trim();
                doctorName = string.IsNullOrWhiteSpace(fullName) ? "غير معروف" : fullName;
            }

            var vm = new HealthStatisticsReportViewModel();

            DateOnly? startDateOnly = startDate.HasValue ? DateOnly.FromDateTime(startDate.Value) : null;
            DateOnly? endDateOnly = endDate.HasValue ? DateOnly.FromDateTime(endDate.Value) : null;

            vm.ReportName = reportName;

            CalculateStatistics(vm,
                startDateOnly.HasValue ? startDateOnly.Value.ToDateTime(TimeOnly.MinValue) : (DateTime?)null,
                endDateOnly.HasValue ? endDateOnly.Value.ToDateTime(TimeOnly.MaxValue) : (DateTime?)null);

            var reportDate = DateTime.Now;
            string adminName = "غير معروف";

            int fixedAdminId = 1;

            var admin = _context.Admins
                .Include(a => a.Users)
                .FirstOrDefault(a => a.AdminId == fixedAdminId);

            if (admin != null)
            {
                var user = admin.Users.FirstOrDefault();
                if (user != null)
                {
                    var fullName = $"{user.Fname} {user.Mname} {user.Lname}".Trim();
                    if (!string.IsNullOrWhiteSpace(fullName))
                        adminName = fullName;
                }
            }

            var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Report.jpg");

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(13).FontFamily("Arial"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(15);

                        col.Item().AlignCenter().Image(logoPath, ImageScaling.FitWidth);

                        col.Item().AlignCenter().Text("التقرير الإحصائي الصحي").FontSize(20).Bold();

                        if (!string.IsNullOrWhiteSpace(reportName))
                        {
                            col.Item().AlignCenter().Text($"عنوان التقرير: {reportName}").Italic();
                        }
                        // دمج التاريخ مع الفترة
                        string periodText = "";

                        if (startDateOnly.HasValue || endDateOnly.HasValue)
                        {
                            periodText = startDateOnly.HasValue && endDateOnly.HasValue
                                ? $"الفترة من {startDateOnly.Value:yyyy-MM-dd} إلى {endDateOnly.Value:yyyy-MM-dd}"
                                : startDateOnly.HasValue
                                    ? $"ابتداءً من: {startDateOnly.Value:yyyy-MM-dd}"
                                    : $"حتى: {endDateOnly.Value:yyyy-MM-dd}";
                        }

                        // في حالة ما فيش فلترة، يظل فارغ
                        string combinedText = $"تاريخ الإنشاء: {reportDate:yyyy-MM-dd}";
                        if (!string.IsNullOrEmpty(periodText))
                        {
                            combinedText += $"   |   {periodText}";
                        }

                        // ثم تضيفه في الـ col:
                        col.Item().AlignCenter().Text(combinedText);
                        col.Item().PaddingTop(10)
                            .AlignRight() // Use AlignRight for Arabic text or AlignLeft if needed
                            .Text("يهدف هذا التقرير إلى تقديم ملخص شامل للإحصائيات الصحية المتعلقة بالمرضى والزيارات خلال الفترة المحددة. يحتوي التقرير على عدد الزيارات قبل وبعد الولادة، التطعيمات، بالإضافة إلى توزيع المرضى حسب الفئات العمرية والحالات الطبية المختلفة.")
                            .FontSize(14);


                        col.Item().PaddingTop(15).Text(": الملخص الإحصائي").Bold().FontSize(16).AlignRight();

                        col.Item().Text($" إجمالي زيارات ما قبل الولادة: {vm.TotalPrenatalVisits}").AlignRight();
                        col.Item().Text($" إجمالي زيارات ما بعد الولادة: {vm.TotalPostnatalVisits}").AlignRight();
                        col.Item().Text($" إجمالي عدد التطعيمات: {vm.TotalVaccinations}").AlignRight();
                        col.Item().Text($" عدد الأمهات: {vm.TotalMothers}").AlignRight();
                        col.Item().Text($" عدد الأطفال: {vm.TotalChildren}").AlignRight();
                        col.Item().Text($" العدد الكلي للمرضى: {vm.TotalPatients}").AlignRight();

                        col.Item().PaddingTop(20).Text($"تم إعداد هذا التقرير من قبل: {doctorName}").AlignRight();

                        col.Item().PaddingTop(50).AlignRight().Text(txt =>
                        {
                            txt.DefaultTextStyle(x => x.FontSize(12).DirectionFromRightToLeft());
                            txt.Span(" -----------------------------: الختم أو التوقيع ");
                        });
                    });
                });
            }).GeneratePdf();

            string safeReportName = string.IsNullOrWhiteSpace(reportName)
                ? "HealthStatisticsReport"
                : reportName.Replace(" ", "_");

            string fileName = $"{safeReportName}.pdf";

            return File(pdf, "application/pdf", fileName);
        }

    }
}




