using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data;
using MCCS1.Models;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using MCCS1.ViewModels;
using System.Security.Claims;
using QuestPDF.Fluent;

namespace MCCS1.Controllers
{
    public class DoctorsController : Controller
    {
        private readonly MCCS1Context _context;

        public DoctorsController(MCCS1Context context)
        {
            _context = context;
        }
        private int GetDoctorIdFromSession()
        {

            return GetCurrentDoctorId(); // أعيد استخدام الدالة التي تجلب ID الطبيب من الـ Claims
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
        // GET: Doctors
        public async Task<IActionResult> Index()
        {
            var mCCS1Context = _context.Doctors.Include(d => d.TypeOfDoctor).Include(d => d.Users);
            return View(await mCCS1Context.ToListAsync());
        }

        // GET: Doctors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.TypeOfDoctor)
                .Include(d => d.Users)
                .FirstOrDefaultAsync(m => m.DoctorId == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // GET: Doctors/Create
        public IActionResult Create()
        {
            ViewData["TypeOfDoctorId"] = new SelectList(_context.TypeOfDoctors, "TypeOfDoctorId", "TypeOfDoctorId");
            ViewData["UsersId"] = new SelectList(_context.Users, "UsersId", "UsersId");
            return View();
        }

        // POST: Doctors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("DoctorId,TypeOfDoctorId,UsersId")] Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["TypeOfDoctorId"] = new SelectList(_context.TypeOfDoctors, "TypeOfDoctorId", "TypeOfDoctorId", doctor.TypeOfDoctorId);
            ViewData["UsersId"] = new SelectList(_context.Users, "UsersId", "UsersId", doctor.UsersId);
            return View(doctor);
        }

        // GET: Doctors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor == null)
            {
                return NotFound();
            }
            ViewData["TypeOfDoctorId"] = new SelectList(_context.TypeOfDoctors, "TypeOfDoctorId", "TypeOfDoctorId", doctor.TypeOfDoctorId);
            ViewData["UsersId"] = new SelectList(_context.Users, "UsersId", "UsersId", doctor.UsersId);
            return View(doctor);
        }

        // POST: Doctors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("DoctorId,TypeOfDoctorId,UsersId")] Doctor doctor)
        {
            if (id != doctor.DoctorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(doctor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!DoctorExists(doctor.DoctorId))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewData["TypeOfDoctorId"] = new SelectList(_context.TypeOfDoctors, "TypeOfDoctorId", "TypeOfDoctorId", doctor.TypeOfDoctorId);
            ViewData["UsersId"] = new SelectList(_context.Users, "UsersId", "UsersId", doctor.UsersId);
            return View(doctor);
        }

        // GET: Doctors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var doctor = await _context.Doctors
                .Include(d => d.TypeOfDoctor)
                .Include(d => d.Users)
                .FirstOrDefaultAsync(m => m.DoctorId == id);
            if (doctor == null)
            {
                return NotFound();
            }

            return View(doctor);
        }

        // POST: Doctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.Doctors.FindAsync(id);
            if (doctor != null)
            {
                _context.Doctors.Remove(doctor);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool DoctorExists(int id)
        {
            return _context.Doctors.Any(e => e.DoctorId == id);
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
