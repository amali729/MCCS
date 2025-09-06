using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MCCS1.Models;
using MCCS1.ViewModels;
using MCCS1.Data;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;
using MCCS1.Enums;
using MCCS1.Services;

namespace MCCS1.Controllers
{
    //HealthProfileController
    public class HealthProfileController : Controller
    {

        private readonly MCCS1Context _context;
        private readonly IEmailService _emailService;

        public HealthProfileController(MCCS1Context context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult PrenatalSection(int? prenatalId, int? visitId, string? searchDate)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null)
                return RedirectToAction("Login", "Account");

            var healthProfile = _context.HealthProfiles
                .Include(h => h.Mothers)
                .FirstOrDefault(h => h.Mothers.Any(m => m.MotherId == motherId.Value));

            if (healthProfile == null)
                return Content("لا يوجد ملف صحي مرتبط بهذه الأم.");

            // 👇 حدد الحمل حسب الـ ID القادم من View، وإن لم يوجد اختر آخر حمل
            var prenatal = _context.Prenatals
                .Include(p => p.Doctor).ThenInclude(d => d.Users)
                .Include(p => p.PrenatalVisits).ThenInclude(v => v.Complications)
                .Where(p => p.HealthProfileId == healthProfile.HealthProfileId)
                .FirstOrDefault(p => p.PrenatalId == prenatalId)
                ?? _context.Prenatals
                    .Include(p => p.Doctor).ThenInclude(d => d.Users)
                    .Include(p => p.PrenatalVisits).ThenInclude(v => v.Complications)
                    .Where(p => p.HealthProfileId == healthProfile.HealthProfileId)
                    .OrderByDescending(p => p.PrenatalId)
                    .FirstOrDefault();

            if (prenatal == null)
            {
                var emptyVm = new PrenatalSectionViewModel
                {
                    HealthProfileId = healthProfile.HealthProfileId,
                    GeneralInfo = new PrenatalGeneralInfo
                    {
                        TypeOfPregnancy = "غير متوفر",
                        Expected_due_date = null,
                        DoctorName = "غير متوفر"
                    },
                    VisitList = new List<PrenatalVisitListItem>(),
                    SelectedVisit = null
                };

                ViewBag.SearchDate = searchDate;
                ViewBag.NoPrenatalData = true;
                return View(emptyVm);
            }

            var visitsQuery = prenatal.PrenatalVisits.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchDate) &&
                DateOnly.TryParse(searchDate, out DateOnly searchDateOnly))
            {
                visitsQuery = visitsQuery.Where(v => v.CurrentDates == searchDateOnly);
            }

            var visits = visitsQuery
                .OrderByDescending(v => v.CurrentDates)
                .Select(v => new PrenatalVisitListItem
                {
                    VisitId = v.PrenatalVisitsId,
                    VisitDate = v.CurrentDates.ToDateTime(TimeOnly.MinValue)
                }).ToList();

            PrenatalVisitDetail? selectedVisit = null;
            if (visitId.HasValue)
            {
                var visit = visitsQuery.FirstOrDefault(v => v.PrenatalVisitsId == visitId.Value);
                if (visit != null)
                {
                    selectedVisit = new PrenatalVisitDetail
                    {
                        VisitDate = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
                        PreviousVisits = visit.PreviousVisits,
                        MUAC = visit.Muac,
                        Hemoglobin = visit.Hemoglobin,
                        HighBloodPressure = visit.HighBloodPressure,
                        PregnancyDurationWeeks = visit.PregnancyDurationWeeks,
                        Tetanus = visit.Tetanus,
                        DoctorName = prenatal.Doctor?.Users?.Fname,
                        Complications = visit.Complications.Select(c => c.Reason).ToList()
                    };
                }
            }

            var vm = new PrenatalSectionViewModel
            {
                HealthProfileId = prenatal.HealthProfileId,
                PrenatalId = prenatal.PrenatalId,
                GeneralInfo = new PrenatalGeneralInfo
                {
                    TypeOfPregnancy = prenatal.TypeOfPregnancy,
                    Expected_due_date = prenatal.ExpectedDueDate,
                    DoctorName = prenatal.Doctor?.Users?.Fname
                },
                VisitList = visits,
                SelectedVisit = selectedVisit
            };

            ViewBag.SearchDate = searchDate;
            return View(vm);
        }
        public IActionResult PregnancyHistory(int? year)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null)
                return RedirectToAction("Login", "Account");

            var healthProfile = _context.HealthProfiles
                .FirstOrDefault(h => h.Mothers.Any(m => m.MotherId == motherId.Value));

            if (healthProfile == null)
                return Content("الملف الصحي غير محدد.");
            var pregnanciesQuery = _context.Prenatals
                .Where(p => p.HealthProfileId == healthProfile.HealthProfileId)
                .ToList(); // <-- جلب البيانات من DB للذاكرة أولاً

            if (year.HasValue)
            {
                pregnanciesQuery = pregnanciesQuery
                    .Where(p =>
                    {
                        DateTime parsedDate;
                        return DateTime.TryParse(p.ExpectedDueDate, out parsedDate) && parsedDate.Year == year.Value;
                    }).ToList();
            }



            var pregnancies = pregnanciesQuery
                .Select(p => new PrenatalPregnancyListItem
                {
                    PregnancyId = p.PrenatalId,
                    TypeOfPregnancy = p.TypeOfPregnancy,
                    ExpectedDueDate = p.ExpectedDueDate
                }).ToList();

            if (!pregnancies.Any())
                return Content("لا توجد سجلات حمل مرتبطة بالملف الصحي.");

            ViewBag.SearchYear = year;
            return View(pregnancies);
        }
        //public IActionResult PrenatalSection(int? visitId, string? searchDate)
        //{
        //    // الحصول على MotherId من الجلسة
        //    var motherId = HttpContext.Session.GetInt32("MotherId");

        //    if (motherId == null)
        //        return RedirectToAction("Login", "Users");

        //    // الحصول على الأم والملف الصحي المرتبط بها
        //    var mother = _context.Mothers
        //        .Include(m => m.HealthProfile)
        //        .FirstOrDefault(m => m.MotherId == motherId.Value);

        //    if (mother == null || mother.HealthProfile == null)
        //        return Content("لا يوجد ملف صحي مرتبط بهذه الأم.");

        //    // تحميل بيانات ما قبل الولادة
        //    var prenatal = _context.Prenatals
        //        .Include(p => p.Doctor).ThenInclude(d => d.Users)
        //        .Include(p => p.PrenatalVisits).ThenInclude(v => v.Complications)
        //        .FirstOrDefault(p => p.HealthProfileId == mother.HealthProfile.HealthProfileId);

        //    if (prenatal == null)
        //    {
        //        var emptyVm = new PrenatalSectionViewModel
        //        {
        //            HealthProfileId = mother.HealthProfile.HealthProfileId,
        //            GeneralInfo = new PrenatalGeneralInfo
        //            {
        //                TypeOfPregnancy = "غير متوفر",
        //                Expected_due_date = null,
        //                DoctorName = "غير متوفر"
        //            },
        //            VisitList = new List<PrenatalVisitListItem>(),
        //            SelectedVisit = null
        //        };

        //        ViewBag.SearchDate = searchDate;
        //        ViewBag.NoPrenatalData = true;
        //        return View(emptyVm);
        //    }


        //    // تصفية الزيارات بالتاريخ إذا تم تمرير التاريخ
        //    var visitsQuery = prenatal.PrenatalVisits.AsQueryable();

        //    if (!string.IsNullOrWhiteSpace(searchDate) &&
        //        DateOnly.TryParse(searchDate, out DateOnly searchDateOnly))
        //    {
        //        visitsQuery = visitsQuery.Where(v => v.CurrentDates == searchDateOnly);
        //    }

        //    var visits = visitsQuery
        //        .OrderByDescending(v => v.CurrentDates)
        //        .Select(v => new PrenatalVisitListItem
        //        {
        //            VisitId = v.PrenatalVisitsId,
        //            VisitDate = v.CurrentDates.ToDateTime(TimeOnly.MinValue)
        //        }).ToList();

        //    // اختيار زيارة محددة إذا تم تمرير VisitId
        //    PrenatalVisitDetail? selectedVisit = null;

        //    if (visitId.HasValue)
        //    {
        //        var visit = visitsQuery.FirstOrDefault(v => v.PrenatalVisitsId == visitId.Value);

        //        if (visit != null)
        //        {
        //            selectedVisit = new PrenatalVisitDetail
        //            {
        //                VisitDate = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
        //                PreviousVisits = visit.PreviousVisits,
        //                MUAC = visit.Muac,
        //                Hemoglobin = visit.Hemoglobin,
        //                HighBloodPressure = visit.HighBloodPressure,
        //                PregnancyDurationWeeks = visit.PregnancyDurationWeeks,
        //                Tetanus = visit.Tetanus,
        //                DoctorName = prenatal.Doctor?.Users?.Fname,
        //                Complications = visit.Complications.Select(c => c.Reason).ToList()
        //            };
        //        }
        //    }

        //    // تجهيز الـ ViewModel
        //    var vm = new PrenatalSectionViewModel
        //    {
        //        HealthProfileId = mother.HealthProfile.HealthProfileId,
        //        GeneralInfo = new PrenatalGeneralInfo
        //        {
        //            TypeOfPregnancy = prenatal.TypeOfPregnancy,
        //            Expected_due_date = prenatal.ExpectedDueDate,
        //            DoctorName = prenatal.Doctor?.Users?.Fname
        //        },
        //        VisitList = visits,
        //        SelectedVisit = selectedVisit
        //    };

        //    ViewBag.SearchDate = searchDate;

        //    return View(vm);
        //}

        public IActionResult PostnatalHistory(int? year)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");

            if (motherId == null)
                return RedirectToAction("Login", "Users");

            var mother = _context.Mothers.FirstOrDefault(m => m.MotherId == motherId.Value);
            if (mother == null)
                return NotFound("الأم غير موجودة.");

            var birthsQuery = _context.Births
                .Where(b => b.MotherId == mother.MotherId)
                .ToList(); // جلب البيانات إلى الذاكرة أولاً

            if (year.HasValue)
            {
                birthsQuery = birthsQuery
                    .Where(b => b.DateOfBirth.Year == year.Value)
                    .ToList();
            }

            ViewBag.SearchYear = year;
            ViewBag.MotherId = mother.MotherId;
            return View(birthsQuery);
        }
        // عرض تفاصيل ولادة محددة مع زيارات ما بعد الولادة
        public IActionResult PostnatalSection(int? birthId, int? visitId, string? searchDate)
        {
            // التأكد من وجود الأم في الجلسة
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null)
                return RedirectToAction("Login", "Users");

            // جلب الملف الصحي المرتبط بالأم
            var healthProfile = _context.HealthProfiles
                .Include(h => h.Mothers)
                .FirstOrDefault(h => h.Mothers.Any(m => m.MotherId == motherId.Value));

            if (healthProfile == null)
                return Content("لا يوجد ملف صحي مرتبط بهذه الأم.");

            // إذا لم يتم تمرير birthId، يتم اختيار آخر ولادة
            var birth = _context.Births
                .Include(b => b.Newborns)
                .Include(b => b.PostnatalVisits).ThenInclude(v => v.Interventions)
                .Include(b => b.PostnatalVisits).ThenInclude(v => v.Complications)
                .Where(b => b.HealthProfileId == healthProfile.HealthProfileId)
                .OrderByDescending(b => b.DateOfBirth)
                .FirstOrDefault(b => !birthId.HasValue || b.BirthId == birthId.Value);

            if (birth == null)
            {
                var emptyVm = new PostnatalSectionViewModel
                {
                    HealthProfileId = healthProfile.HealthProfileId,
                    MotherId = 0,
                    Birth = new BirthInfo
                    {
                        TypeOfBirth = "غير متوفر",
                        Result = "غير متوفر",
                        PlaceOfBirth = "غير متوفر",
                        DateOfBirth = DateTime.MinValue
                    },
                    Newborns = new List<NewbornInfo>(),
                    VisitList = new List<PostnatalVisitListItem>(),
                    SelectedVisit = null
                };

                ViewBag.SearchDate = searchDate;
                ViewBag.NoPostnatalData = true;
                return View(emptyVm);
            }

            var allVisits = birth.PostnatalVisits.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchDate) &&
                DateTime.TryParse(searchDate, out DateTime searchDateValue))
            {
                allVisits = allVisits.Where(v => v.CurrentDates.ToDateTime(TimeOnly.MinValue) == searchDateValue.Date);
            }

            var visitList = allVisits
                .OrderByDescending(v => v.CurrentDates)
                .Select(v => new PostnatalVisitListItem
                {
                    VisitId = v.PostnatalVisitsId,
                    VisitDate = v.CurrentDates.ToDateTime(TimeOnly.MinValue)
                }).ToList();

            PostnatalVisitDetail? selectedVisit = null;

            if (visitId.HasValue)
            {
                var visit = allVisits.FirstOrDefault(v => v.PostnatalVisitsId == visitId.Value);

                if (visit != null)
                {
                    selectedVisit = new PostnatalVisitDetail
                    {
                        VisitDate = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
                        PreviousVisits = visit.PreviousVisits,
                        MUAC = visit.Muac,
                        Hemoglobin = visit.Hemoglobin,
                        Interventions = visit.Interventions.Select(i => i.Reason).ToList(),
                        Complications = visit.Complications.Select(c => c.Reason).ToList()
                    };
                }
            }

            var vm = new PostnatalSectionViewModel
            {
                HealthProfileId = birth.HealthProfileId,
                MotherId = birth.BirthId,
                Birth = new BirthInfo
                {
                    TypeOfBirth = birth.TypeOfBirth,
                    FolicAcid = birth.FolicAcid,
                    Result = birth.Result,
                    PlaceOfBirth = birth.PlaceOfBirth,
                    DateOfBirth = birth.DateOfBirth.ToDateTime(TimeOnly.MinValue)
                },
                Newborns = birth.Newborns.Select(n => new NewbornInfo
                {
                    NumberOfBirths = n.NumberOfBirths,
                    AgeAtBirth = n.AgeAtBirth,
                    Weights = n.Weights,
                    Height = n.Height,
                    BirthResult = n.BirthResult,
                    Nutrition = n.Nutrition
                }).ToList(),
                VisitList = visitList,
                SelectedVisit = selectedVisit
            };

            ViewBag.SearchDate = searchDate;
            return View(vm);
        }

        //        public IActionResult PostnatalSection(int? visitId, string? searchDate)
        //        {
        //            // الحصول على MotherId من الجلسة
        //            var motherId = HttpContext.Session.GetInt32("MotherId");

        //            if (motherId == null)
        //                return RedirectToAction("Login", "Users");

        //            // الحصول على الأم والملف الصحي المرتبط بها
        //            var mother = _context.Mothers
        //                .Include(m => m.HealthProfile)
        //                .FirstOrDefault(m => m.MotherId == motherId.Value);

        //            if (mother == null || mother.HealthProfile == null)
        //                return Content("لا يوجد ملف صحي مرتبط بهذه الأم.");

        //            int healthProfileId = mother.HealthProfile.HealthProfileId;

        //            // 3. جلب سجلات الولادات المرتبطة بالملف الصحي
        //            var births = _context.Births
        //                .Where(b => b.HealthProfileId == healthProfileId)
        //                .ToList();
        //            if (!births.Any())
        //            {
        //                var emptyVm = new PostnatalSectionViewModel
        //                {
        //                    HealthProfileId = mother.HealthProfile.HealthProfileId,
        //                    Birth = new BirthInfo
        //                    {
        //                        TypeOfBirth = "غير متوفر",
        //                        //FolicAcid = "غير متوفر",
        //                        Result = "غير متوفر",
        //                        PlaceOfBirth = "غير متوفر",
        //                        DateOfBirth = DateTime.MinValue // أو null إذا كان النوع يسمح
        //                    },
        //                    Newborns = new List<NewbornInfo>(),
        //                    VisitList = new List<PostnatalVisitListItem>(),
        //                    SelectedVisit = null
        //                };

        //                ViewBag.SearchDate = searchDate;
        //                ViewBag.NoPostnatalData = true;
        //                return View(emptyVm);
        //            }


        //            foreach (var birth in births)
        //            {
        //                _context.Entry(birth).Collection(b => b.Newborns).Load();
        //                _context.Entry(birth).Collection(b => b.PostnatalVisits)
        //                    .Query()
        //                    .Include(v => v.Interventions)
        //                    .Include(v => v.Complications)
        //                    .Load();
        //            }

        //            var allVisits = births.SelectMany(b => b.PostnatalVisits).AsQueryable();

        //          if (!string.IsNullOrWhiteSpace(searchDate) &&
        //    DateOnly.TryParse(searchDate, out DateOnly searchDateOnly))
        //{
        //    allVisits = allVisits.Where(v => v.CurrentDates == searchDateOnly);
        //}


        //            var visitList = allVisits
        //                .OrderByDescending(v => v.CurrentDates)
        //                .Select(v => new PostnatalVisitListItem
        //                {
        //                    VisitId = v.PostnatalVisitsId,
        //                    VisitDate = v.CurrentDates.ToDateTime(TimeOnly.MinValue)
        //                }).ToList();

        //            PostnatalVisitDetail? selectedVisit = null;

        //            if (visitId.HasValue)
        //            {
        //                var visit = allVisits.FirstOrDefault(v => v.PostnatalVisitsId == visitId.Value);

        //                if (visit != null)
        //                {
        //                    selectedVisit = new PostnatalVisitDetail
        //                    {
        //                        VisitDate = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
        //                        PreviousVisits = visit.PreviousVisits,
        //                        MUAC = visit.Muac,
        //                        Hemoglobin = visit.Hemoglobin,
        //                        Interventions = visit.Interventions.Select(i => i.Reason).ToList(),
        //                        Complications = visit.Complications.Select(c => c.Reason).ToList()
        //                    };
        //                }
        //            }

        //            var firstBirth = births.First();

        //            var vm = new PostnatalSectionViewModel
        //            {
        //                HealthProfileId = healthProfileId,
        //                MotherId = motherId,

        //                Birth = new BirthInfo
        //                {
        //                    TypeOfBirth = firstBirth.TypeOfBirth,
        //                    FolicAcid = firstBirth.FolicAcid,
        //                    Result = firstBirth.Result,
        //                    PlaceOfBirth = firstBirth.PlaceOfBirth,
        //                    DateOfBirth = firstBirth.DateOfBirth.ToDateTime(TimeOnly.MinValue)
        //                },
        //                Newborns = firstBirth.Newborns.Select(n => new NewbornInfo
        //                {
        //                    NumberOfBirths = n.NumberOfBirths,
        //                    AgeAtBirth = n.AgeAtBirth,
        //                    Weights = n.Weights,
        //                    Height = n.Height,
        //                    BirthResult = n.BirthResult,
        //                    Nutrition = n.Nutrition
        //                }).ToList(),
        //                VisitList = visitList,
        //                SelectedVisit = selectedVisit
        //            };

        //            ViewBag.SearchDate = searchDate;
        //            return View(vm);
        //        }



        public IActionResult LaboratorySection(string? searchType)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");

            if (motherId == null)
                return RedirectToAction("Login", "Users");

            var mother = _context.Mothers
                .Include(m => m.HealthProfile)
                .FirstOrDefault(m => m.MotherId == motherId.Value);

            if (mother == null || mother.HealthProfile == null)
                return Content("لا يوجد ملف صحي مرتبط بهذه الأم.");

            int healthProfileId = mother.HealthProfile.HealthProfileId;

            var testsQuery = _context.MedicalTests
                .Where(t => t.HealthProfileId == healthProfileId)
                .Include(t => t.LabSpecialist)
                    .ThenInclude(ls => ls.Users)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchType))
            {
                testsQuery = testsQuery.Where(t => t.ExaminationType.Contains(searchType));
            }

            var tests = testsQuery
                .OrderByDescending(t => t.Date)
                .Select(t => new LaboratoryTestViewModel
                {
                    TestType = t.ExaminationType,
                    Date = t.Date,
                    Result = t.Result.ToString(),
                    MeasuringUnit = t.MeasruingUnit,
                    LabSpecialistName = t.LabSpecialist.Users.Fname + " " + t.LabSpecialist.Users.Lname
                }).ToList();

            var vm = new LaboratorySectionViewModel
            {
                HealthProfileId = healthProfileId,
                MotherId = mother.MotherId, 

                LabTests = tests
            };

            ViewBag.SearchType = searchType;
            return View(vm);
        }


        public IActionResult ChildVaccinationSection(int? childId, string search)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");

            if (motherId == null)
                return RedirectToAction("Login", "Users");

            var children = _context.Children
                .Where(c => c.MotherId == motherId)
                .Select(c => new ChildInfoViewModel
                {
                    ChildId = c.ChildId,
                    FullName = c.Fname + " " + c.Mname + " " + c.Lname
                })
                .ToList();

            int selectedChildId = childId ?? children.FirstOrDefault()?.ChildId ?? 0;

            var selectedChild = _context.Children
                .Where(c => c.ChildId == selectedChildId)
                .Select(c => new SelectedChildDetailViewModel
                {
                    ChildId = c.ChildId,
                    FullName = c.Fname + " " + c.Mname + " " + c.Lname,
                    Sex = c.Sex,
                    Age = c.Age,
                    DateOfBirth = c.DateOfBirth.ToDateTime(TimeOnly.MinValue)
                })
                .FirstOrDefault();

            var vaccinationCarts = _context.VaccinationCart1s
                .Include(vc => vc.Vaccines)
                    .ThenInclude(v => v.Dose1s)
                //.Include(vc => vc.Vaccines.AgeOfCategory)
                .Include(vc => vc.Doctor)
                    .ThenInclude(d => d.Users)
                .Where(vc => vc.ChildId == selectedChildId)
                .ToList();

            var vaccinationRecords = vaccinationCarts.Select(vc => new ChildVaccinationDetail
            {
                VaccineName = vc.Vaccines.VaccinesName,
                //AgeCategory = vc.Vaccines.AgeOfCategory.Name,
                DoseDate = vc.Vaccines.Dose1s.OrderByDescending(d => d.DateOfDose).Select(d => d.DateOfDose).FirstOrDefault(),
                DateOfBack = vc.Vaccines.Dose1s.OrderByDescending(d => d.DateOfBack).Select(d => d.DateOfBack).FirstOrDefault(),
                NameOfFacility = vc.NameOfFacility ?? "Unknown",
                DoctorName = vc.Doctor != null
                    ? vc.Doctor.Users.Fname + " " + vc.Doctor.Users.Lname
                    : "N/A"
            })
            .Where(r => string.IsNullOrEmpty(search) || r.VaccineName.Contains(search, StringComparison.OrdinalIgnoreCase)) // filter here
            .ToList();

            var vm = new ChildVaccinationViewModel
            {
                //HealthProfileId = healthProfileId,
                Children = children,
                MotherId = motherId,
                SelectedChild = selectedChild,
                VaccinationRecords = vaccinationRecords
            };

            return View(vm);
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

        [HttpGet]
        public IActionResult AddMedicalTest(int healthProfileId)
        {
            var model = new AddMedicalTestViewModel
            {
                HealthProfileId = healthProfileId,
                Date = DateTime.Now // اليوم بشكل افتراضي
            };

            // تمرير أنواع الفحوصات إلى ViewBag
            ViewBag.ExaminationTypes = Enum.GetValues(typeof(ExaminationType))
                .Cast<ExaminationType>()
                .Select(e => new SelectListItem
                {
                    Value = e.ToString(),
                    Text = e.GetType().GetMember(e.ToString())[0]
                            .GetCustomAttributes(typeof(System.ComponentModel.DataAnnotations.DisplayAttribute), false)
                            .Cast<System.ComponentModel.DataAnnotations.DisplayAttribute>()
                            .FirstOrDefault()?.Name ?? e.ToString()
                }).ToList();

            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> AddMedicalTest(AddMedicalTestViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ExaminationTypes = Enum.GetValues(typeof(ExaminationType))
                    .Cast<ExaminationType>()
                    .Select(e => new SelectListItem
                    {
                        Value = e.ToString(),
                        Text = e.GetType().GetMember(e.ToString())[0]
                                .GetCustomAttributes(typeof(DisplayAttribute), false)
                                .Cast<DisplayAttribute>()
                                .FirstOrDefault()?.Name ?? e.ToString()
                    }).ToList();
                return View(model);
            }

            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var labSpecialist = _context.LabSpecialists.FirstOrDefault(ls => ls.UsersId == userId);
            if (labSpecialist == null)
                return Content("You are not authorized to add medical tests.");

            var healthProfile = await _context.HealthProfiles
                .FirstOrDefaultAsync(h => h.HealthProfileId == model.HealthProfileId);

            if (healthProfile == null)
            {
                ModelState.AddModelError("HealthProfileId", "رقم الملف الصحي غير موجود.");
                return View(model);
            }

            var test = new MedicalTest
            {
                ExaminationType = model.ExaminationType.ToString(),
                Result = (double)model.Result,
                MeasruingUnit = model.MeasuringUnit,
                Date = model.Date,
                HealthProfileId = model.HealthProfileId,
                LabSpecialistId = labSpecialist.LabSpecialistId
            };

            _context.MedicalTests.Add(test);
            await _context.SaveChangesAsync();

            var motherWithUser = await _context.Mothers
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.HealthProfileId == model.HealthProfileId);

            if (motherWithUser != null && !string.IsNullOrEmpty(motherWithUser.Users.Email))
            {
                string email = motherWithUser.Users.Email;
                string subject = "تمت إضافة نتيجة فحص جديدة";
                string message = $@"
        عزيزتي الأم،<br>
        تم إضافة نتيجة فحص جديد من نوع <b>{model.ExaminationType}</b>.<br>
        التاريخ: <b>{model.Date:yyyy-MM-dd}</b><br>
        النتيجة: <b>{model.Result} {model.MeasuringUnit}</b><br>
        نتمنى لكِ دوام الصحة والعافية.
    ";

                await _emailService.SendEmailAsync(email, subject, message);
            }

            //return RedirectToAction("Index", "MedicalTest", new { healthProfileId = model.HealthProfileId });
            return RedirectToAction("Index", "MedicalTests");
        }
        private async Task<Mother?> GetMotherByHealthProfileId(int healthProfileId)
        {
            return await _context.Mothers
                .FirstOrDefaultAsync(m => m.HealthProfileId == healthProfileId);
        }
        [HttpGet]
        public IActionResult DoctorViewLab(int? motherId, string? searchType)
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return Unauthorized();

            var treatedMotherIds = _context.AppointmentBookings
                .Where(a => a.DoctorId == doctorId)
                .Select(a => a.MotherId)
                .Distinct()
                .ToList();

            var mothersList = _context.Mothers
                .Where(m => treatedMotherIds.Contains(m.MotherId))
                .Select(m => new SelectListItem
                {
                    Value = m.MotherId.ToString(),
                    Text = m.Users.Fname + " " + m.Users.Mname + " " + m.Users.Lname
                })
                .ToList();

            var vm = new DoctorLabViewModel
            {
                SelectedMotherId = motherId,
                Mothers = mothersList
            };

            if (motherId.HasValue && treatedMotherIds.Contains(motherId.Value))
            {
                var mother = _context.Mothers
                    .Include(m => m.HealthProfile)
                    .FirstOrDefault(m => m.MotherId == motherId.Value);

                if (mother != null && mother.HealthProfile != null)
                {
                    var testsQuery = _context.MedicalTests
                        .Where(t => t.HealthProfileId == mother.HealthProfile.HealthProfileId)
                        .Include(t => t.LabSpecialist)
                        .ThenInclude(ls => ls.Users)
                        .AsQueryable();

                    if (!string.IsNullOrWhiteSpace(searchType))
                        testsQuery = testsQuery.Where(t => t.ExaminationType.Contains(searchType));

                    var tests = testsQuery
                        .OrderByDescending(t => t.Date)
                        .Select(t => new LaboratoryTestViewModel
                        {
                            TestType = t.ExaminationType,
                            Date = t.Date,
                            Result = t.Result.ToString(),
                            MeasuringUnit = t.MeasruingUnit,
                            LabSpecialistName = t.LabSpecialist.Users.Fname + " " + t.LabSpecialist.Users.Lname
                        })
                        .ToList();

                    vm.LaboratoryData = new LaboratorySectionViewModel
                    {
                        HealthProfileId = mother.HealthProfile.HealthProfileId,
                        MotherId = mother.MotherId,
                        LabTests = tests
                    };

                    // تحميل الأنواع فقط من نفس فحوصات هذه الأم
                    vm.AllTestTypes = tests
                        .Select(t => t.TestType)
                        .Distinct()
                        .OrderBy(t => t)
                        .ToList();
                }
            }

            ViewBag.SearchType = searchType;
            return View(vm);
        }


        //[HttpGet]
        //public IActionResult DoctorViewLab(int? motherId, string? searchType)
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //    {
        //        return Unauthorized(); // أو Redirect لصفحة تسجيل دخول
        //    }

        //    // جلب أمهات تعامل معهن هذا الطبيب من جدول الحجوزات
        //    var treatedMotherIds = _context.AppointmentBookings
        //        .Where(a => a.DoctorId == doctorId)
        //        .Select(a => a.MotherId)
        //        .Distinct()
        //        .ToList();

        //    var mothersList = _context.Mothers
        //        .Where(m => treatedMotherIds.Contains(m.MotherId))
        //        .Select(m => new SelectListItem
        //        {
        //            Value = m.MotherId.ToString(),
        //            Text = m.Users.Fname + " " + m.Users.Mname + " " + m.Users.Lname
        //        })
        //        .ToList();

        //    var vm = new DoctorLabViewModel
        //    {
        //        SelectedMotherId = motherId,
        //        Mothers = mothersList
        //    };

        //    if (motherId.HasValue && treatedMotherIds.Contains(motherId.Value))
        //    {
        //        var mother = _context.Mothers
        //            .Include(m => m.HealthProfile)
        //            .FirstOrDefault(m => m.MotherId == motherId.Value);

        //        if (mother != null && mother.HealthProfile != null)
        //        {
        //            var testsQuery = _context.MedicalTests
        //                .Where(t => t.HealthProfileId == mother.HealthProfile.HealthProfileId)
        //                .Include(t => t.LabSpecialist)
        //                .ThenInclude(ls => ls.Users)
        //                .AsQueryable();

        //            if (!string.IsNullOrWhiteSpace(searchType))
        //                testsQuery = testsQuery.Where(t => t.ExaminationType.Contains(searchType));

        //            var tests = testsQuery
        //                .OrderByDescending(t => t.Date)
        //                .Select(t => new LaboratoryTestViewModel
        //                {
        //                    TestType = t.ExaminationType,
        //                    Date = t.Date,
        //                    Result = t.Result.ToString(),
        //                    MeasuringUnit = t.MeasruingUnit,
        //                    LabSpecialistName = t.LabSpecialist.Users.Fname + " " + t.LabSpecialist.Users.Lname
        //                })
        //                .ToList();

        //            vm.LaboratoryData = new LaboratorySectionViewModel
        //            {
        //                HealthProfileId = mother.HealthProfile.HealthProfileId,
        //                MotherId = mother.MotherId,
        //                LabTests = tests
        //            };
        //        }
        //    }

        //    ViewBag.SearchType = searchType;
        //    return View(vm);
        //}






    }
}
