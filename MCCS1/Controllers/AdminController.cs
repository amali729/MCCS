using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data;
using MCCS1.Models;
using MCCS1.ViewModels;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCCS1.Services;
using MCCS1.Enums;
using MCCS1.Extensions;
using Microsoft.Data.SqlClient;
using System.IO.Compression;

namespace MCCS1.Controllers
{
    public class AdminController : Controller
    {
        private readonly MCCS1Context _context;
        private readonly DoctorScheduleGeneratorService _scheduleService;
        private readonly IWebHostEnvironment _hostEnvironment;
        private const int FixedAdminId = 11;
        private readonly string connectionString = @"Server=DESKTOP-GUBIKCM\MSSQLSERVER1;Database=MCCS1;Trusted_Connection=True;TrustServerCertificate=True;";



        public AdminController(MCCS1Context context, DoctorScheduleGeneratorService scheduleService, IWebHostEnvironment hostEnvironment)
        {
            _context = context;
            _scheduleService = scheduleService;
            _hostEnvironment = hostEnvironment;

        }


        public IActionResult ReportEntries()
        {
            var reports = _context.ReportEntries.OrderByDescending(r => r.CreatedAt).ToList();

            return View(reports);
        }

        [HttpPost]
        public IActionResult DeleteReport(int id)
        {
            var report = _context.ReportEntries.Find(id);
            if (report != null)
            {
                var filePath = Path.Combine(_hostEnvironment.WebRootPath, "Reports", report.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                _context.ReportEntries.Remove(report);
                _context.SaveChanges();
            }
            return RedirectToAction("ReportEntries");
        }
        [HttpPost]
        [ValidateAntiForgeryToken] // مهم جداً للحماية من هجمات CSRF
        public async Task<IActionResult> DeleteAllReports()
        {
            // 1. حذف الملفات من مجلد "Reports"
            var reportsToDelete = await _context.ReportEntries.ToListAsync();
            foreach (var report in reportsToDelete)
            {
                var filePath = Path.Combine(_hostEnvironment.WebRootPath, "Reports", report.FileName);
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }
            }

            // 2. حذف جميع السجلات من قاعدة البيانات
            _context.ReportEntries.RemoveRange(_context.ReportEntries);
            await _context.SaveChangesAsync();

            // 3. إعادة التوجيه إلى صفحة إدارة التقارير مع رسالة نجاح
            TempData["SuccessMessage"] = "تم حذف جميع التقارير بنجاح.";
            return RedirectToAction("ReportEntries"); // أو اسم الـ Action الذي يعرض قائمة التقارير
        }
        public IActionResult MotherChildStats(DateTime? startDate, DateTime? endDate)
        {
            int adminId = 11;

            var mothersQuery = _context.Mothers
                .Where(m => m.Users.AdminId == adminId);

            if (startDate.HasValue && endDate.HasValue)
            {
                mothersQuery = mothersQuery.Where(m =>
                    m.Users.Created >= DateOnly.FromDateTime(startDate.Value) &&
                    m.Users.Created <= DateOnly.FromDateTime(endDate.Value));
            }

            var mothers = mothersQuery.ToList();

            var motherIds = mothers.Select(m => m.MotherId).ToList();

            var children = _context.Children
                .Where(c => c.MotherId.HasValue && motherIds.Contains(c.MotherId.Value))
                .ToList();

            var prenatalCount = _context.PrenatalVisits
                .Where(p => motherIds.Contains(p.Prenatal.MotherId))
                .Where(p => !startDate.HasValue || (
                    p.CurrentDates >= DateOnly.FromDateTime(startDate.Value) &&
                    p.CurrentDates <= DateOnly.FromDateTime(endDate.Value)))
                .Select(p => p.Prenatal.MotherId)
                .Distinct()
                .Count();

            var postnatalCount = _context.PostnatalVisits
                .Where(p => motherIds.Contains(p.Birth.MotherId))
                .Where(p => !startDate.HasValue || (
                    p.CurrentDates >= DateOnly.FromDateTime(startDate.Value) &&
                    p.CurrentDates <= DateOnly.FromDateTime(endDate.Value)))
                .Select(p => p.Birth.MotherId)
                .Distinct()
                .Count();

            var user = _context.Users1s.FirstOrDefault(u => u.UsersId == adminId);
            string adminName = user != null
                ? $"{user.Fname} {user.Mname} {user.Lname}".Trim()
                : "غير معروف";

            var viewModel = new MotherChildStatsViewModel
            {
                MotherCount = mothers.Count,
                ChildCount = children.Count,
                AdminName = adminName,
                ReportDate = DateTime.Now,
                StartDate = startDate,
                EndDate = endDate,
                PrenatalMotherCount = prenatalCount,
                PostnatalMotherCount = postnatalCount
            };

            return View(viewModel);
        }



        public IActionResult ExportMotherChildStatsPdf(DateTime? startDate, DateTime? endDate, string reportName) // Added reportName parameter
        {
            int adminId = 11;

            var mothers = _context.Mothers
                .Where(m => m.Users.AdminId == adminId);

            if (startDate.HasValue && endDate.HasValue)
            {
                mothers = mothers.Where(m =>
                    m.Users.Created >= DateOnly.FromDateTime(startDate.Value) &&
                    m.Users.Created <= DateOnly.FromDateTime(endDate.Value));
            }

            var motherList = mothers.ToList();
            var motherIds = motherList.Select(m => m.MotherId).ToList();

            var children = _context.Children
                .Where(c => c.MotherId.HasValue && motherIds.Contains(c.MotherId.Value))
                .ToList();

            var prenatalCount = _context.PrenatalVisits
                .Where(p => motherIds.Contains(p.Prenatal.MotherId))
                .Where(p => !startDate.HasValue || (
                    p.CurrentDates >= DateOnly.FromDateTime(startDate.Value) &&
                    p.CurrentDates <= DateOnly.FromDateTime(endDate.Value)))
                .Select(p => p.Prenatal.MotherId)
                .Distinct()
                .Count();

            var postnatalCount = _context.PostnatalVisits
                .Where(p => motherIds.Contains(p.Birth.MotherId))
                .Where(p => !startDate.HasValue || (
                    p.CurrentDates >= DateOnly.FromDateTime(startDate.Value) &&
                    p.CurrentDates <= DateOnly.FromDateTime(endDate.Value)))
                .Select(p => p.Birth.MotherId)
                .Distinct()
                .Count();

            // ✅ تم التصحيح لاستخدام جدول Users الصحيح
            var user = _context.Users.FirstOrDefault(u => u.AdminId == adminId);
            string adminName = user != null
                ? $"{user.Fname} {user.Mname} {user.Lname}".Trim()
                : "غير معروف";

            var reportDate = DateTime.Now;

            var pdf = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(14).FontFamily("Arial"));

                    var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Report.jpg");

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().AlignCenter().Image(logoPath, ImageScaling.FitWidth);

                        col.Item().AlignCenter().Text($"المحافظة: حضرموت    المديرية: المكلاء    نوع الجلسة: ثابت    التاريخ تقرير: {reportDate:yyyy-MM-dd HH:mm}").FontSize(13);

                        col.Item().AlignCenter().Text("📊 إحصائيات الأمهات والأطفال").FontSize(20).SemiBold();
                        if (startDate.HasValue && endDate.HasValue)
                        {
                            col.Item().AlignCenter().Text($"من: {startDate:yyyy-MM-dd}                     إلى: {endDate:yyyy-MM-dd}");
                        }
                        col.Item().PaddingTop(10)
        .AlignRight()
        .Text("هذا التقرير يقدّم ملخصًا عن عدد الأمهات والأطفال المسجلين، بالإضافة إلى حالات الأمهات أثناء الحمل وبعد الولادة خلال الفترة المحددة. يهدف التقرير إلى دعم التخطيط الصحي وتقديم صورة واضحة عن توزيع المرضى.")
        .FontSize(14);
                        col.Item().Text($"عدد الأمهات: {motherList.Count}").AlignRight();
                        col.Item().Text($"عدد الأطفال: {children.Count}").AlignRight();
                        col.Item().Text($"عدد الأمهات الحوامل: {prenatalCount}").AlignRight();
                        col.Item().Text($"عدد الأمهات بعد الولادة: {postnatalCount}").AlignRight();
                        col.Item().Text($" المسؤول: {adminName}").AlignRight();

                        col.Item().PaddingTop(50).AlignRight().Text(txt =>
                        {
                            txt.DefaultTextStyle(x => x.FontSize(12).DirectionFromRightToLeft());
                            txt.Span("-----------------: الختم أو التوقيع");
                        });
                    });

                    page.Footer().AlignCenter().Text(txt =>
                    {
                        txt.Span("الصفحة ");
                        txt.CurrentPageNumber();
                        txt.Span(" / ");
                        txt.TotalPages();
                    });
                });
            }).GeneratePdf();

            // Use the provided reportName, ensuring it's not null or empty
            string fileName = string.IsNullOrWhiteSpace(reportName) ? "MotherChildStatsReport.pdf" : $"{reportName}.pdf";
            return File(pdf, "application/pdf", fileName); // Changed to use fileName
        }

        [HttpGet]
        public IActionResult VaccineUsageReport(DateTime? startDate, DateTime? endDate)
        {
            // الخطوة 1: جلب جميع أسماء اللقاحات من جدول 'Vaccine1'
            // هذا يضمن أننا نحصل على قائمة بجميع اللقاحات المتاحة في النظام،
            // بغض النظر عما إذا كانت قد استخدمت أم لا.
            var allVaccineNames = _context.Vaccines1s // **تم التغيير هنا: من .Vaccines إلى .Vaccine1**
                                         .Select(v => v.VaccinesName)
                                         .Distinct() // نستخدم Distinct لضمان أن كل اسم لقاح فريد يظهر مرة واحدة فقط
                                         .ToList();

            // الخطوة 2: بناء استعلام لبيانات استخدام الجرعات ضمن الفترة المحددة
            // هذا الاستعلام سيحتوي فقط على الجرعات التي تم إعطاؤها.
            var dosesQuery = _context.Dose1s.AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                dosesQuery = dosesQuery.Where(d => d.DateOfDose.Date >= startDate.Value.Date &&
                                                    d.DateOfDose.Date <= endDate.Value.Date);
            }

            // الخطوة 3: تجميع الاستخدامات الفعلية للقاحات التي تم إعطاؤها في الفترة المحددة.
            // هذه القائمة ستحتوي فقط على اللقاحات التي لديها UsageCount > 0
            var actualUsage = dosesQuery
                .Include(d => d.Vaccines) // هذا الـ Include يجب أن يكون صحيحًا، أي أن Dose1s لديه خاصية ملاحة اسمها 'Vaccines' تشير إلى جدول اللقاحات
                .GroupBy(d => d.Vaccines.VaccinesName) // وتأكد أن d.Vaccines.VaccinesName هو المسار الصحيح لاسم اللقاح
                .Select(g => new VaccineUsageItem
                {
                    VaccineName = g.Key,
                    UsageCount = g.Count() // عدد الجرعات المعطاة لهذا اللقاح
                })
                .ToList();

            // الخطوة 4: دمج قائمة جميع اللقاحات (من الخطوة 1) مع الاستخدامات الفعلية (من الخطوة 3).
            // هذا يضمن أن كل لقاح من جدول 'Vaccine1' سيظهر.
            // إذا لم يكن له استخدام فعلي (غير موجود في actualUsage)، فسيتم تعيين UsageCount = 0.
            var combinedUsage = allVaccineNames
                .Select(vaccineName => new VaccineUsageItem
                {
                    VaccineName = vaccineName,
                    // البحث عن استخدام هذا اللقاح في قائمة الاستخدامات الفعلية
                    // إذا وُجد، خذ UsageCount، وإلا فعيّن 0
                    UsageCount = actualUsage.FirstOrDefault(au => au.VaccineName == vaccineName)?.UsageCount ?? 0
                })
                .OrderBy(v => v.VaccineName) // ترتيب اللقاحات أبجديًا لسهولة القراءة
                .ToList();

            var model = new VaccineUsageReportViewModel
            {
                StartDate = startDate,
                EndDate = endDate,
                VaccineUsages = combinedUsage // إسناد القائمة الكاملة (بما في ذلك الصفرية) إلى الـ ViewModel
            };

            return View(model);
        }

        [HttpPost]
        public IActionResult ExportVaccineUsagePdf(DateTime? startDate, DateTime? endDate, string reportName)
        {
            // الخطوة 1: جلب جميع أسماء اللقاحات الفريدة (كما في دالة العرض)
            var allVaccineNames = _context.Vaccines1s // **تم التغيير هنا: من .Vaccines إلى .Vaccine1**
                                         .Select(v => v.VaccinesName)
                                         .Distinct()
                                         .ToList();

            // الخطوة 2: بناء استعلام لبيانات استخدام الجرعات ضمن الفترة المحددة
            var dosesQuery = _context.Dose1s.AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                dosesQuery = dosesQuery.Where(d => d.DateOfDose.Date >= startDate.Value.Date &&
                                                    d.DateOfDose.Date <= endDate.Value.Date);
            }

            // الخطوة 3: تجميع الاستخدامات الفعلية
            var actualUsage = dosesQuery
                .Include(d => d.Vaccines) // هذا الـ Include يجب أن يكون صحيحًا
                .GroupBy(d => d.Vaccines.VaccinesName) // وتأكد أن d.Vaccines.VaccinesName هو المسار الصحيح لاسم اللقاح
                .Select(g => new VaccineUsageItem
                {
                    VaccineName = g.Key,
                    UsageCount = g.Count()
                })
                .ToList();

            // الخطوة 4: دمج جميع اللقاحات مع الاستخدامات، مع تعيين 0 للاستخدامات غير الموجودة
            // هذا يضمن ظهور جميع اللقاحات في تقرير PDF أيضًا.
            var vaccineUsages = allVaccineNames
                .Select(vaccineName => new VaccineUsageItem
                {
                    VaccineName = vaccineName,
                    UsageCount = actualUsage.FirstOrDefault(au => au.VaccineName == vaccineName)?.UsageCount ?? 0
                })
                .OrderBy(v => v.VaccineName) // ترتيب أبجدي للقاحات في التقرير
                .ToList();

            var reportDate = DateTime.Now;
            var adminName = "غير معروف";

            // محاولة الحصول على معلومات المسؤول
            var admin = _context.Admins
                .Include(a => a.Users)
                .FirstOrDefault(a => a.AdminId == FixedAdminId);

            if (admin != null && admin.Users != null && admin.Users.Any())
            {
                var user = admin.Users.FirstOrDefault();
                if (user != null)
                {
                    var fullName = $"{user.Fname} {user.Mname} {user.Lname}".Trim();
                    adminName = string.IsNullOrWhiteSpace(fullName) ? "غير معروف" : fullName;
                }
            }

            var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Report.jpg");

            // بناء مستند PDF باستخدام QuestPDF
            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(14).FontFamily("Arial")); // تأكد من توفر الخط أو استخدم خطًا آخر يدعم العربية

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().AlignCenter().Image(logoPath, ImageScaling.FitWidth);
                        col.Item().AlignCenter().Text($"المحافظة: حضرموت    المديرية: المكلاء    نوع الجلسة: ثابت    التاريخ تقرير: {reportDate:yyyy-MM-dd HH:mm}").FontSize(13);
                        col.Item().AlignCenter().Text($"📊 أحصائيات استخدام اللقاحات").FontSize(18).SemiBold();

                        if (startDate.HasValue && endDate.HasValue)
                        {
                            col.Item().AlignCenter().Text($"من: {startDate:yyyy-MM-dd}                     إلى: {endDate:yyyy-MM-dd}");
                        }
                        col.Item().PaddingTop(10)
    .AlignRight()
    .Text("يعرض هذا التقرير ملخصًا لاستخدام اللقاحات خلال الفترة المحددة، ويهدف إلى توضيح أنواع اللقاحات المتوفرة وعدد مرات استخدامها لدعم التخطيط ومتابعة سير العمل في التطعيم.")
    .FontSize(14);
                        // إضافة بيانات اللقاحات، بما في ذلك تلك ذات الاستخدام الصفر
                        foreach (var item in vaccineUsages)
                        {
                            col.Item().Text($"نوع اللقاح: {item.VaccineName} - عدد الاستخدام: {item.UsageCount}").AlignRight();
                        }

                        col.Item().PaddingTop(50).AlignRight().Text(txt =>
                        {
                            txt.DefaultTextStyle(x => x.FontSize(12).DirectionFromRightToLeft());
                            txt.Span(" -----------------: الختم أو التوقيع ");
                        });
                    });

                    page.Footer().AlignCenter().Text(txt =>
                    {
                        txt.Span("الصفحة ");
                        txt.CurrentPageNumber();
                        txt.Span(" / ");
                        txt.TotalPages();
                    });
                });
            }).GeneratePdf();

            // تجهيز اسم الملف وتخزينه
            var finalReportName = string.IsNullOrWhiteSpace(reportName) ? "تقرير استخدام اللقاحات" : reportName;
            var safeFileName = $"{string.Join("_", finalReportName.Split(Path.GetInvalidFileNameChars()))}.pdf";

            var reportsPath = Path.Combine(_hostEnvironment.WebRootPath, "Reports");

            if (!Directory.Exists(reportsPath))
                Directory.CreateDirectory(reportsPath);

            var filePath = Path.Combine(reportsPath, safeFileName);
            System.IO.File.WriteAllBytes(filePath, pdf);

            // تسجيل إدخال التقرير
            var reportEntry = new ReportEntry
            {
                AdminId = FixedAdminId,
                AdminName = adminName,
                FileName = safeFileName,
                CreatedAt = reportDate
            };

            _context.ReportEntries.Add(reportEntry);
            _context.SaveChanges();

            return File(pdf, "application/pdf", safeFileName);
        }
        [HttpGet]
        public IActionResult MedicalTestReport()
        {
            var vm = new MedicalTestReportViewModel
            {
                StartDate = DateTime.Today.AddDays(-30),
                EndDate = DateTime.Today,
                AvailableExaminationTypes = Enum.GetNames(typeof(ExaminationType)).ToList()
            };

            var query = _context.MedicalTests.AsQueryable();

            if (vm.StartDate.HasValue)
            {
                query = query.Where(x => x.Date.Date >= vm.StartDate.Value.Date);
            }

            if (vm.EndDate.HasValue)
            {
                query = query.Where(x => x.Date.Date <= vm.EndDate.Value.Date);
            }

            // ***** التعديل هنا: تحويل الـ string إلى enum عند تجميع البيانات *****
            // نحتاج لجلب البيانات أولاً إلى الذاكرة لأن Entity Framework لا يستطيع ترجمة Enum.Parse إلى SQL
            var medicalTestsInMem = query.ToList();

            vm.TotalTests = medicalTestsInMem.Count();

            // التجميع باستخدام الـ enum بعد التحويل
            var groupedByEnum = medicalTestsInMem
                .Where(x => Enum.IsDefined(typeof(ExaminationType), x.ExaminationType)) // تأكد أن السلسلة النصية تمثل قيمة enum صحيحة
                .GroupBy(x => (ExaminationType)Enum.Parse(typeof(ExaminationType), x.ExaminationType))
                .ToDictionary(g => g.Key, g => g.Count());

            // لضمان وجود جميع أنواع الفحوصات (حتى لو كانت 0)
            var allExaminationTypes = Enum.GetValues(typeof(ExaminationType)).Cast<ExaminationType>().ToList();
            vm.TestCountsByType = new Dictionary<ExaminationType, int>();
            foreach (var type in allExaminationTypes)
            {
                vm.TestCountsByType[type] = groupedByEnum.ContainsKey(type) ? groupedByEnum[type] : 0;
            }

            return View(vm);
        }

        // POST: لمعالجة التصفية عند الضغط على زر "تصفية"
        [HttpPost]
        public IActionResult MedicalTestReport(MedicalTestReportViewModel model)
        {
            model.AvailableExaminationTypes = Enum.GetNames(typeof(ExaminationType)).ToList();

            var query = _context.MedicalTests.AsQueryable();

            // ***** التعديل هنا: استخدام string للمقارنة إذا كان SelectedExaminationType موجودًا *****
            if (!string.IsNullOrEmpty(model.SelectedExaminationType))
            {
                // لا حاجة للتحويل هنا، نقارن string بـ string مباشرة
                query = query.Where(x => x.ExaminationType == model.SelectedExaminationType);
            }

            if (model.StartDate.HasValue)
            {
                query = query.Where(x => x.Date.Date >= model.StartDate.Value.Date);
            }

            if (model.EndDate.HasValue)
            {
                query = query.Where(x => x.Date.Date <= model.EndDate.Value.Date);
            }

            // ***** التعديل هنا: جلب البيانات أولاً ثم التحويل والتجميع *****
            var medicalTestsInMem = query.ToList(); // جلب البيانات إلى الذاكرة

            model.TotalTests = medicalTestsInMem.Count();

            // التجميع باستخدام الـ enum بعد التحويل اليدوي
            var groupedByEnum = medicalTestsInMem
                .Where(x => Enum.IsDefined(typeof(ExaminationType), x.ExaminationType))
                .GroupBy(x => (ExaminationType)Enum.Parse(typeof(ExaminationType), x.ExaminationType))
                .ToDictionary(g => g.Key, g => g.Count());

            // لضمان وجود جميع أنواع الفحوصات (حتى لو كانت 0)
            var allExaminationTypes = Enum.GetValues(typeof(ExaminationType)).Cast<ExaminationType>().ToList();
            model.TestCountsByType = new Dictionary<ExaminationType, int>();
            foreach (var type in allExaminationTypes)
            {
                model.TestCountsByType[type] = groupedByEnum.ContainsKey(type) ? groupedByEnum[type] : 0;
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult ExportMedicalTestReportToPdf(DateTime? startDate, DateTime? endDate, string? selectedExaminationType, string? reportName)
        {
            var reportDate = DateTime.Now;
            var adminName = "غير معروف";

            var admin = _context.Admins
                .Include(a => a.Users)
                .FirstOrDefault(a => a.AdminId == FixedAdminId);

            if (admin != null && admin.Users.Any())
            {
                var user = admin.Users.FirstOrDefault();
                if (user != null)
                {
                    var fullName = $"{user.Fname} {user.Mname} {user.Lname}".Trim();
                    adminName = string.IsNullOrWhiteSpace(fullName) ? "غير معروف" : fullName;
                }
            }

            var tests = _context.MedicalTests.AsQueryable();

            // ***** التعديل هنا: استخدام string للمقارنة في فلتر الـ PDF *****
            if (!string.IsNullOrWhiteSpace(selectedExaminationType))
            {
                tests = tests.Where(t => t.ExaminationType == selectedExaminationType);
            }

            if (startDate.HasValue)
                tests = tests.Where(t => t.Date.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                tests = tests.Where(t => t.Date.Date <= endDate.Value.Date);

            // ***** التعديل هنا: جلب البيانات أولاً ثم التحويل والتجميع للـ PDF *****
            var medicalTestsInMemForPdf = tests.ToList(); // جلب البيانات إلى الذاكرة

            var totalTests = medicalTestsInMemForPdf.Count();

            // التجميع باستخدام الـ enum بعد التحويل اليدوي
            var actualTestCountsByType = medicalTestsInMemForPdf
                .Where(x => Enum.IsDefined(typeof(ExaminationType), x.ExaminationType))
                .GroupBy(x => (ExaminationType)Enum.Parse(typeof(ExaminationType), x.ExaminationType))
                .ToDictionary(g => g.Key, g => g.Count());

            var allExaminationTypes = Enum.GetValues(typeof(ExaminationType)).Cast<ExaminationType>().ToList();
            var testCountsForPdf = new List<dynamic>();

            foreach (var type in allExaminationTypes)
            {
                var count = actualTestCountsByType.ContainsKey(type) ? actualTestCountsByType[type] : 0;
                testCountsForPdf.Add(new { Type = type.GetDisplayName(), Count = count });
            }
            testCountsForPdf = testCountsForPdf.OrderBy(x => x.Type).ToList();

            var logoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "Report.jpg");

            var pdf = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.DefaultTextStyle(x => x.FontSize(14).FontFamily("Arial"));

                    page.Content().Column(col =>
                    {
                        col.Spacing(10);
                        col.Item().AlignCenter().Image(logoPath, ImageScaling.FitWidth);
                        col.Item().AlignCenter().Text($"المحافظة: حضرموت    المديرية: المكلاء    نوع الجلسة: ثابت    تاريخ التقرير: {reportDate:yyyy-MM-dd HH:mm}").FontSize(13);
                        col.Item().AlignCenter().Text("📄 تقرير التحاليل الطبية").FontSize(18).SemiBold();

                        if (startDate.HasValue && endDate.HasValue)
                        {
                            col.Item().AlignCenter().Text($"من: {startDate:yyyy-MM-dd}                     إلى: {endDate:yyyy-MM-dd}");
                        }


                        // الوصف
                        col.Item().PaddingTop(10)
                            .AlignRight()
                            .Text("يعرض هذا التقرير ملخصًا لأنواع التحاليل الطبية المنفذة وعددها خلال الفترة المحددة، بهدف متابعة توزيع الحالات وتحسين جودة الخدمات المخبرية.")
                            .FontSize(14);

                        if (!string.IsNullOrWhiteSpace(selectedExaminationType))
                        {
                            // يعرض اسم الـ enum الصحيح، وليس القيمة الرقمية
                            // هنا نستخدم قيمة selectedExaminationType مباشرة (هي string)
                            col.Item().Text($"نوع التحليل المختار: {selectedExaminationType}").AlignRight();
                        }

                        col.Item().Text($"إجمالي عدد التحاليل: {totalTests}").AlignRight();

                        foreach (var item in testCountsForPdf)
                        {
                            col.Item().Text($"{item.Count} : عدد تحاليل النوع {item.Type}").AlignRight();
                        }

                        col.Item().Text($"المسؤول: {adminName}").AlignRight();

                        col.Item().PaddingTop(50).AlignRight().Text(txt =>
                        {
                            txt.DefaultTextStyle(x => x.FontSize(12).DirectionFromRightToLeft());
                            txt.Span(" -----------------: الختم أو التوقيع ");
                        });
                    });

                    page.Footer().AlignCenter().Text(txt =>
                    {
                        txt.Span("الصفحة ");
                        txt.CurrentPageNumber();
                        txt.Span(" / ");
                        txt.TotalPages();
                    });
                });
            }).GeneratePdf();

            string safeReportName = string.IsNullOrWhiteSpace(reportName) ? "MedicalTestReport" : reportName.Replace(" ", "_");
            string fileName = $"{safeReportName}.pdf";
            var reportsPath = Path.Combine(_hostEnvironment.WebRootPath, "Reports");

            if (!Directory.Exists(reportsPath))
                Directory.CreateDirectory(reportsPath);

            var filePath = Path.Combine(reportsPath, fileName);
            System.IO.File.WriteAllBytes(filePath, pdf);

            var reportEntry = new ReportEntry
            {
                AdminId = FixedAdminId,
                AdminName = adminName,
                FileName = fileName,
                CreatedAt = reportDate
            };

            _context.ReportEntries.Add(reportEntry);
            _context.SaveChanges();

            return File(pdf, "application/pdf", fileName);
        }

        // زر توليد الجداول
        public async Task<IActionResult> GenerateSchedules()
        {
            await _scheduleService.GenerateWeeklySchedulesAsync();
            TempData["Message"] = "✅ تم إنشاء الجداول الأسبوعية بنجاح.";
            return View("GenerateSchedules");
        }

        public IActionResult ReportTypes()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Backup()
        {
            return View();
        }

        // POST: Handles the backup request
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Backup(string fileType, string fileNamePrefix) // Assuming you kept BackupDatabase as the Action name
        {
            string databaseName = "MCCS1"; // Your database name

            // The fixed backup folder path on drive C:
            string backupFolder = @"C:\MCCS_DB_Backups"; // Keeping the more descriptive name

            try
            {
                // Create the backup folder if it doesn't exist
                if (!Directory.Exists(backupFolder))
                {
                    Directory.CreateDirectory(backupFolder);
                }

                string finalFileName;
                // Generate the final file name based on user's prefix or default
                if (!string.IsNullOrWhiteSpace(fileNamePrefix))
                {
                    // If user provides a prefix, use ONLY that as the base for the file name.
                    // We'll still add the .bak or .zip extension later.
                    finalFileName = fileNamePrefix;
                }
                else
                {
                    // If no prefix is provided, use the default format (database name + timestamp)
                    string timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                    finalFileName = $"{databaseName}_Backup_{timestamp}";
                }

                string backupFileNameWithExtension = $"{finalFileName}.bak";
                string backupFilePath = Path.Combine(backupFolder, backupFileNameWithExtension);

                // Execute the SQL Server backup command
                string backupSql = $@"BACKUP DATABASE [{databaseName}] TO DISK = '{backupFilePath}' WITH NOFORMAT, NOINIT, NAME = N'Full Backup of {databaseName}', SKIP, NOREWIND, NOUNLOAD, STATS = 10";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    await connection.OpenAsync();
                    using (SqlCommand command = new SqlCommand(backupSql, connection))
                    {
                        command.CommandTimeout = 300; // 5 minutes timeout for large backups
                        await command.ExecuteNonQueryAsync();
                    }
                }

                string finalFileForUser = backupFileNameWithExtension; // Default to .bak file

                // If ZIP type is requested
                if (fileType == "zip")
                {
                    string zipFileName = $"{finalFileName}.zip"; // Use the same finalFileName base
                    string zipFilePath = Path.Combine(backupFolder, zipFileName);

                    if (System.IO.File.Exists(zipFilePath))
                    {
                        System.IO.File.Delete(zipFilePath); // Delete any old ZIP file with the same name
                    }

                    using (FileStream zipToOpen = new FileStream(zipFilePath, FileMode.Create))
                    {
                        using (ZipArchive archive = new ZipArchive(zipToOpen, ZipArchiveMode.Create))
                        {
                            // Add the .bak file to the ZIP archive. Keep its original name inside the ZIP.
                            archive.CreateEntryFromFile(backupFilePath, backupFileNameWithExtension);
                        }
                    }

                    // Delete the regular backup file after compression
                    System.IO.File.Delete(backupFilePath);

                    finalFileForUser = zipFileName; // Update the file name for the user to the ZIP file
                }

                // Send success message to TempData
                TempData["SuccessMessage"] = $"تم إنشاء النسخة الاحتياطية بنجاح! تم حفظ الملف باسم: **{finalFileForUser}** في المسار: **{backupFolder}**";

                return RedirectToAction("Backup"); // Redirect to the same page after the operation
            }
            catch (Exception ex)
            {
                // Send error message to TempData
                TempData["ErrorMessage"] = $"❌ حدث خطأ أثناء إنشاء النسخة الاحتياطية: {ex.Message}";
                // You might want to log the exception here: _logger.LogError(ex, "Failed to create database backup.");
                return RedirectToAction("Backup");
            }
        }

    }
}