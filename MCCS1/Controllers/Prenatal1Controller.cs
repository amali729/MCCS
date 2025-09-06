using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MCCS1.Models;
using MCCS1.ViewModels;
using MCCS1.Data;

namespace MCCS1.Controllers
{
    public class Prenatal1Controller : Controller
    {
        private readonly MCCS1Context _context;

        public Prenatal1Controller(MCCS1Context context)
        {
            _context = context;
        }

        // GET: Prenatal1
        /*public async Task<IActionResult> Index()
        {
            var mccs1Context = _context.Prenatals.Include(p => p.Doctor).Include(p => p.HealthProfile).Include(p => p.Mother);
            return View(await mccs1Context.ToListAsync());
        }*/

        //   public IActionResult Index(int motherId, int prenatalId)
        //{
        //    var prenatal = _context.Prenatals
        //        .Include(p => p.Mother)
        //            .ThenInclude(m => m.Users)
        //        .Include(p => p.Doctor)
        //            .ThenInclude(d => d.Users)
        //        .Include(p => p.PrenatalVisits)
        //            .ThenInclude(v => v.Complications)
        //        .FirstOrDefault(p => p.PrenatalId == prenatalId && p.MotherId == motherId);

        //    if (prenatal == null)
        //    {
        //        return NotFound();
        //    }

        //    var viewModel = new PrenatalDetailsViewModel
        //    {
        //        PrenatalId = prenatal.PrenatalId,
        //        MotherId = prenatal.MotherId,
        //        MotherName = prenatal.Mother.Users.Fname + " " + prenatal.Mother.Users.Lname,
        //        TypeOfPregnancy = prenatal.TypeOfPregnancy,
        //        ExpectedDueDate = prenatal.ExpectedDueDate,
        //        DoctorName = prenatal.Doctor?.Users.Fname + " " + prenatal.Doctor?.Users.Lname,
        //        Interventions = prenatal.Interventions.Select(i => new InterventionViewModel
        //        {
        //            InterventionsId = i.InterventionsId,
        //            Reason = i.Reason,
        //        }).ToList(),
        //        Visits = prenatal.PrenatalVisits.Select(v => new PrenatalVisitViewModel
        //        {
        //            PrenatalVisitsId = v.PrenatalVisitsId,
        //            CurrentDates = v.CurrentDates.ToDateTime(TimeOnly.MinValue),
        //            PreviousVisits = v.PreviousVisits,
        //            Muac = v.Muac,
        //            Hemoglobin = v.Hemoglobin,
        //            Tetanus = v.Tetanus,
        //            PregnancyDurationWeeks = v.PregnancyDurationWeeks,
        //            HighBloodPressure = v.HighBloodPressure,
        //            Complications = v.Complications.Select(c => new ComplicationViewModel
        //            {
        //                ComplicationsId = c.ComplicationsId,
        //                Reason= c.Reason
        //            }).ToList(),


        //        }).ToList()
        //    };

        //    return View(viewModel);
        //}

        //public IActionResult Index(int motherId, int prenatalId, string? searchTerm)
        //{
        //    var prenatal = _context.Prenatals
        //        .Include(p => p.Mother).ThenInclude(m => m.Users)
        //        .Include(p => p.Doctor).ThenInclude(d => d.Users)
        //        .Include(p => p.PrenatalVisits).ThenInclude(v => v.Complications)
        //        .FirstOrDefault(p => p.PrenatalId == prenatalId && p.MotherId == motherId);

        //    if (prenatal == null)
        //    {
        //        return NotFound();
        //    }

        //    // تجهيز قائمة الزيارات
        //    var visits = prenatal.PrenatalVisits.AsQueryable();

        //    // ✅ البحث داخل الزيارات
        //    if (!string.IsNullOrWhiteSpace(searchTerm))
        //    {
        //        searchTerm = searchTerm.Trim();

        //        // البحث بالتاريخ (السنة) أو عدد الأسابيع أو الضغط
        //        visits = visits.Where(v =>
        //            v.CurrentDates.Year.ToString().Contains(searchTerm) ||
        //            v.PregnancyDurationWeeks.ToString().Contains(searchTerm) ||
        //            v.HighBloodPressure.ToString().Contains(searchTerm)
        //        );
        //    }

        //    var viewModel = new PrenatalDetailsViewModel
        //    {
        //        PrenatalId = prenatal.PrenatalId,
        //        MotherId = prenatal.MotherId,
        //        MotherName = prenatal.Mother.Users.Fname + " " + prenatal.Mother.Users.Lname,
        //        TypeOfPregnancy = prenatal.TypeOfPregnancy,
        //        ExpectedDueDate = prenatal.ExpectedDueDate,
        //        DoctorName = prenatal.Doctor?.Users.Fname + " " + prenatal.Doctor?.Users.Lname,
        //        Interventions = prenatal.Interventions.Select(i => new InterventionViewModel
        //        {
        //            InterventionsId = i.InterventionsId,
        //            Reason = i.Reason,
        //        }).ToList(),

        //        Visits = visits.Select(v => new PrenatalVisitViewModel
        //        {
        //            PrenatalVisitsId = v.PrenatalVisitsId,
        //            CurrentDates = v.CurrentDates.ToDateTime(TimeOnly.MinValue),
        //            PreviousVisits = v.PreviousVisits,
        //            Muac = v.Muac,
        //            Hemoglobin = v.Hemoglobin,
        //            Tetanus = v.Tetanus,
        //            PregnancyDurationWeeks = v.PregnancyDurationWeeks,
        //            HighBloodPressure = v.HighBloodPressure,
        //            Complications = v.Complications.Select(c => new ComplicationViewModel
        //            {
        //                ComplicationsId = c.ComplicationsId,
        //                Reason = c.Reason
        //            }).ToList(),
        //        }).ToList()
        //    };

        //    ViewBag.CurrentFilter = searchTerm;

        //    return View(viewModel);
        //}

        public IActionResult Index(int motherId, int prenatalId)
        {
            var prenatal = _context.Prenatals
                .Include(p => p.Mother)
                    .ThenInclude(m => m.Users)
                .Include(p => p.Doctor)
                    .ThenInclude(d => d.Users)
                .Include(p => p.PrenatalVisits)
                    .ThenInclude(v => v.Complications)
                .FirstOrDefault(p => p.PrenatalId == prenatalId && p.MotherId == motherId);

            if (prenatal == null)
            {
                return NotFound();
            }

            var viewModel = new PrenatalDetailsViewModel
            {
                PrenatalId = prenatal.PrenatalId,
                MotherId = prenatal.MotherId,
                MotherName = prenatal.Mother.Users.Fname + " " + prenatal.Mother.Users.Lname,
                TypeOfPregnancy = prenatal.TypeOfPregnancy,
                ExpectedDueDate = prenatal.ExpectedDueDate,
                interventionNottes = prenatal.Nots,
                DoctorName = prenatal.Doctor?.Users.Fname + " " + prenatal.Doctor?.Users.Lname,

                Interventions = prenatal.Interventions.Select(i => new InterventionViewModel
                {
                    InterventionsId = i.InterventionsId,
                    Reason = i.Reason,
                }).ToList(),
                Visits = prenatal.PrenatalVisits.Select(v => new PrenatalVisitViewModel
                {
                    PrenatalVisitsId = v.PrenatalVisitsId,
                    CurrentDates = v.CurrentDates.ToDateTime(TimeOnly.MinValue),
                    PreviousVisits = v.PreviousVisits,
                    Muac = v.Muac,
                    Hemoglobin = v.Hemoglobin,
                    Tetanus = v.Tetanus,
                    PregnancyDurationWeeks = v.PregnancyDurationWeeks,
                    HighBloodPressure = v.HighBloodPressure,
                    extraNotes = v.Nots,
                    Complications = v.Complications.Select(c => new ComplicationViewModel
                    {
                        ComplicationsId = c.ComplicationsId,
                        Reason = c.Reason
                    }).ToList(),


                }).ToList()
            };

            return View(viewModel);
        }

        // GET: إضافة زيارة
        [HttpGet]
        public IActionResult Create(int motherId, int prenatalId)
        {
            var viewModel = new PrenatalVisitInputViewModel
            {
                MotherId = motherId,
                PrenatalId = prenatalId,
                AvailableComplications = _context.Complications.ToList()
            };

            return View(viewModel);
        }

        //// GET: إضافة زيارة
        //[HttpGet]
        //public IActionResult Create(int motherId, int prenatalId)
        //{
        //    var viewModel = new PrenatalVisitInputViewModel
        //    {
        //        MotherId = motherId,
        //        PrenatalId = prenatalId,
        //        AvailableComplications = _context.Complications.ToList()
        //    };

        //    return View(viewModel);
        //}


        // POST: حفظ الزيارة
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PrenatalVisitInputViewModel viewModel)
        {
            if (!ModelState.IsValid)
                return View(viewModel);

            // ✅ Fetch existing complications from the database by their IDs
            var complications = await _context.Complications
                .Where(c => viewModel.Complications.Contains(c.ComplicationsId))
                .ToListAsync();

            int previousVisitsCount = await _context.PrenatalVisits
               .CountAsync(v => v.PrenatalId == viewModel.PrenatalId);
            var visit = new PrenatalVisit
            {
                PrenatalId = viewModel.PrenatalId,
                CurrentDates = DateOnly.FromDateTime(viewModel.CurrentDates),
                PreviousVisits = previousVisitsCount,
                Muac = viewModel.Muac,
                Hemoglobin = viewModel.Hemoglobin,
                Tetanus = viewModel.Tetanus,
                PregnancyDurationWeeks = viewModel.PregnancyDurationWeeks,
                HighBloodPressure = viewModel.HighBloodPressure,
                Nots = viewModel.extraNotes // ✅ Correctly associating existing complications
            };

            _context.PrenatalVisits.Add(visit);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index), new { motherId = viewModel.MotherId, prenatalId = viewModel.PrenatalId });
        }
        // GET: إضافة زيارة
        //[HttpGet]
        //public IActionResult Create(int motherId, int prenatalId)
        //{
        //    var viewModel = new PrenatalVisitInputViewModel
        //    {
        //        MotherId = motherId,
        //        PrenatalId = prenatalId,
        //        AvailableComplications = _context.Complications.ToList()
        //    };

        //    return View(viewModel);
        //}


        //// POST: حفظ الزيارة
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(PrenatalVisitInputViewModel viewModel)
        //{
        //    if (!ModelState.IsValid)
        //        return View(viewModel);

        //    // ✅ Fetch existing complications from the database by their IDs
        //    var complications = await _context.Complications
        //        .Where(c => viewModel.Complications.Contains(c.ComplicationsId))
        //        .ToListAsync();

        //    //var visit = new PrenatalVisit
        //    //{
        //    //    PrenatalId = viewModel.PrenatalId,
        //    //    CurrentDates = DateOnly.FromDateTime(viewModel.CurrentDates),
        //    //    PreviousVisits = viewModel.PreviousVisits,
        //    //    Muac = viewModel.Muac,
        //    //    Hemoglobin = viewModel.Hemoglobin,
        //    //    Tetanus = viewModel.Tetanus,
        //    //    PregnancyDurationWeeks = viewModel.PregnancyDurationWeeks,
        //    //    HighBloodPressure = viewModel.HighBloodPressure,
        //    //    Complications = complications // ✅ Correctly associating existing complications
        //    //};
        //    // حساب عدد الزيارات السابقة لهذا الحمل
        //    int previousVisitsCount = await _context.PrenatalVisits
        //        .CountAsync(v => v.PrenatalId == viewModel.PrenatalId);

        //    var visit = new PrenatalVisit
        //    {
        //        PrenatalId = viewModel.PrenatalId,
        //        CurrentDates = DateOnly.FromDateTime(viewModel.CurrentDates),
        //        PreviousVisits = previousVisitsCount, // ✅ يتم تعيينه تلقائياً
        //        Muac = viewModel.Muac,
        //        Hemoglobin = viewModel.Hemoglobin,
        //        Tetanus = viewModel.Tetanus,
        //        PregnancyDurationWeeks = viewModel.PregnancyDurationWeeks,
        //        HighBloodPressure = viewModel.HighBloodPressure,
        //        Complications = complications
        //    };


        //    _context.PrenatalVisits.Add(visit);
        //    await _context.SaveChangesAsync();

        //    return RedirectToAction(nameof(Index), new { motherId = viewModel.MotherId, prenatalId = viewModel.PrenatalId });
        //}




        // GET: Create new prenatal record
        [HttpGet]
        public IActionResult CreatePrenatalRecord()
        {
            // You may want to send list of mothers without any prenatal record here if needed
            return View(new CreatePrenatalRecordViewModel());
        }

        // POST: Create new prenatal record
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePrenatalRecord(CreatePrenatalRecordViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            // 1. Create the Prenatal1 record
            var prenatal = new Prenatal
            {
                MotherId = model.MotherId,
                TypeOfPregnancy = model.TypeOfPregnancy,
                ExpectedDueDate = model.ExpectedDueDate.ToString(),
                DoctorId = model.DoctorId
            };

            _context.Prenatals.Add(prenatal);
            await _context.SaveChangesAsync();

            // 2. Create the first PrenatalVisit
            var firstVisit = new PrenatalVisit
            {
                PrenatalId = prenatal.PrenatalId,
                CurrentDates = DateOnly.FromDateTime(model.CurrentDates),
                //PreviousVisits = int.TryParse(model.PreviousVisits, out int previousVisits) ? previousVisits : 0,
                PreviousVisits = 0, // ✅ دائماً صفر لأول زيارة

                Muac = ParseDoubleOrNull(model.Muac),
                Hemoglobin = ParseDoubleOrNull(model.Hemoglobin),
                Tetanus = ParseIntOrNull(model.Tetanus),
                PregnancyDurationWeeks = ParseIntOrNull(model.PregnancyDurationWeeks),
                HighBloodPressure = model.HighBloodPressure
            };

            _context.PrenatalVisits.Add(firstVisit);
            await _context.SaveChangesAsync();

            // 3. Add Interventions
            foreach (var intervention in model.Interventions)
            {
                if (!string.IsNullOrWhiteSpace(intervention.Reason))
                {
                    _context.Interventions.Add(new Intervention
                    {
                        PrenatalId = prenatal.PrenatalId,
                        Reason = intervention.Reason
                    });
                }
            }

            // 4. Add Complications
            foreach (var complication in model.Complications)
            {
                if (!string.IsNullOrWhiteSpace(complication.Reason))
                {
                    _context.Complications.Add(new Complication
                    {
                        PrenatalVisitsId = firstVisit.PrenatalVisitsId,
                        Reason = complication.Reason
                    });
                }
            }

            await _context.SaveChangesAsync();

            // Redirect anywhere you want
            return RedirectToAction("PrenatalMothers", "Doctor");
            // Go back to list after success
        }

        // Helpers to parse strings
        private double? ParseDoubleOrNull(string input)
        {
            if (double.TryParse(input, out var result))
                return result;
            return null;
        }

        private int? ParseIntOrNull(string input)
        {
            if (int.TryParse(input, out var result))
                return result;
            return null;
        }



        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //        return NotFound();

        //    var visit = await _context.PrenatalVisits
        //        .FirstOrDefaultAsync(v => v.PrenatalVisitsId == id);

        //    if (visit == null)
        //        return NotFound();

        //    var viewModel = new PrenatalVisitInputViewModel
        //    {
        //        PrenatalVisitsId = visit.PrenatalVisitsId,
        //        PrenatalId = visit.PrenatalId,
        //        CurrentDates = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
        //        PreviousVisits = visit.PreviousVisits,
        //        Muac = visit.Muac,
        //        Hemoglobin = visit.Hemoglobin,
        //        Tetanus = visit.Tetanus,
        //        PregnancyDurationWeeks = visit.PregnancyDurationWeeks,
        //        HighBloodPressure = visit.HighBloodPressure,
        //        extraNotes = visit.Nots
        //    };

        //    return View(viewModel);
        //}

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var visit = await _context.PrenatalVisits
                .FirstOrDefaultAsync(v => v.PrenatalVisitsId == id);

            if (visit == null)
                return NotFound();

            // هنا نجلب Prenatal المرتبط بزيارة المتابعة
            var prenatal = await _context.Prenatals
                .FirstOrDefaultAsync(p => p.PrenatalId == visit.PrenatalId);

            var viewModel = new PrenatalVisitInputViewModel
            {
                PrenatalVisitsId = visit.PrenatalVisitsId,
                PrenatalId = visit.PrenatalId,
                CurrentDates = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
                PreviousVisits = visit.PreviousVisits,
                Muac = visit.Muac,
                Hemoglobin = visit.Hemoglobin,
                Tetanus = visit.Tetanus,
                PregnancyDurationWeeks = visit.PregnancyDurationWeeks,
                HighBloodPressure = visit.HighBloodPressure,
                extraNotes = visit.Nots,
                MotherId = prenatal != null ? prenatal.MotherId : 0
            };

            return View(viewModel);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(PrenatalVisitInputViewModel inputModel)
        {
            if (!ModelState.IsValid)
                return View(inputModel);

            var visit = await _context.PrenatalVisits
                .FirstOrDefaultAsync(v => v.PrenatalVisitsId == inputModel.PrenatalVisitsId);

            if (visit == null)
                return NotFound();

            // تحديث الحقول
            visit.CurrentDates = DateOnly.FromDateTime(inputModel.CurrentDates);
            visit.PreviousVisits = inputModel.PreviousVisits;
            visit.Muac = inputModel.Muac;
            visit.Hemoglobin = inputModel.Hemoglobin;
            visit.Tetanus = inputModel.Tetanus;
            visit.PregnancyDurationWeeks = inputModel.PregnancyDurationWeeks;
            visit.HighBloodPressure = inputModel.HighBloodPressure;
            visit.Nots = inputModel.extraNotes; // ✅ إضافة الملاحظات

            await _context.SaveChangesAsync();

            var motherId = await _context.Prenatals
                .Where(p => p.PrenatalId == inputModel.PrenatalId)
                .Select(p => p.MotherId)
                .FirstOrDefaultAsync();

            return RedirectToAction(nameof(Index), new { motherId, prenatalId = inputModel.PrenatalId });
        }

        // -------------------------
        // EDIT: Edit Visit
        // -------------------------
        // GET: تعديل زيارة
        //public async Task<IActionResult> Edit(int? id)
        //{
        //    if (id == null)
        //        return NotFound();

        //    var visit = await _context.PrenatalVisits
        //        .Include(v => v.Complications) // 👈 include existing selected complications
        //        .FirstOrDefaultAsync(v => v.PrenatalVisitsId == id);

        //    if (visit == null)
        //        return NotFound();

        //    var viewModel = new PrenatalVisitInputViewModel
        //    {
        //        PrenatalVisitsId = visit.PrenatalVisitsId,
        //        PrenatalId = visit.PrenatalId,
        //        CurrentDates = visit.CurrentDates.ToDateTime(TimeOnly.MinValue),
        //        PreviousVisits = visit.PreviousVisits,
        //        Muac = visit.Muac,
        //        Hemoglobin = visit.Hemoglobin,
        //        Tetanus = visit.Tetanus,
        //        PregnancyDurationWeeks = visit.PregnancyDurationWeeks,
        //        HighBloodPressure = visit.HighBloodPressure,

        //        Complications = visit.Complications.Select(c => c.ComplicationsId).ToList(),
        //        AvailableComplications = await _context.Complications.ToListAsync()
        //    };

        //    return View(viewModel);
        //}



        //// POST: تعديل زيارة
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(PrenatalVisitInputViewModel inputModel)
        //{
        //    if (!ModelState.IsValid)
        //    {
        //        inputModel.AvailableComplications = await _context.Complications.ToListAsync();
        //        return View(inputModel);
        //    }

        //    var visit = await _context.PrenatalVisits
        //        .Include(v => v.Complications)
        //        .FirstOrDefaultAsync(v => v.PrenatalVisitsId == inputModel.PrenatalVisitsId);

        //    if (visit == null)
        //        return NotFound();

        //    // Update fields
        //    visit.CurrentDates = DateOnly.FromDateTime(inputModel.CurrentDates);
        //    visit.PreviousVisits = inputModel.PreviousVisits;
        //    visit.Muac = inputModel.Muac;
        //    visit.Hemoglobin = inputModel.Hemoglobin;
        //    visit.Tetanus = inputModel.Tetanus;
        //    visit.PregnancyDurationWeeks = inputModel.PregnancyDurationWeeks;
        //    visit.HighBloodPressure = inputModel.HighBloodPressure;

        //    // Update complications
        //    visit.Complications.Clear(); // Remove old links
        //    var selectedComplications = await _context.Complications
        //        .Where(c => inputModel.Complications.Contains(c.ComplicationsId))
        //        .ToListAsync();
        //    visit.Complications = selectedComplications;

        //    await _context.SaveChangesAsync();

        //    var motherId = await _context.Prenatals
        //        .Where(p => p.PrenatalId == inputModel.PrenatalId)
        //        .Select(p => p.MotherId)
        //        .FirstOrDefaultAsync();

        //    return RedirectToAction(nameof(Index), new { motherId, prenatalId = inputModel.PrenatalId });
        //}


        // -------------------------
        // DELETE: Delete Visit
        // -------------------------
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var visit = await _context.PrenatalVisits.FindAsync(id);
            if (visit == null)
            {
                return NotFound();
            }
            return View(visit);
        }

        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var visit = await _context.PrenatalVisits.FindAsync(id);
        //    if (visit != null)
        //    {
        //        _context.PrenatalVisits.Remove(visit);
        //        await _context.SaveChangesAsync();
        //    }

        //    return RedirectToAction(nameof(Index), new { motherId = Request.Query["motherId"], prenatalId = visit?.PrenatalId });
        //}

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var visit = await _context.PrenatalVisits
                .Include(v => v.Prenatal)
                .Include(v => v.Complications) // 👈 تأكد من تضمين المضاعفات
                .FirstOrDefaultAsync(v => v.PrenatalVisitsId == id);

            if (visit == null)
                return NotFound();

            int motherId = visit.Prenatal.MotherId;
            int prenatalId = visit.PrenatalId;

            // ✅ أولاً حذف المضاعفات المرتبطة
            if (visit.Complications != null)
                _context.Complications.RemoveRange(visit.Complications);

            // ✅ ثم حذف الزيارة
            _context.PrenatalVisits.Remove(visit);
            await _context.SaveChangesAsync();

            return RedirectToAction("Index", new { motherId = motherId, prenatalId = prenatalId });
        }

        // GET: Prenatal1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Prenatals == null)
            {
                return NotFound();
            }

            var prenatal1 = await _context.Prenatals
                .Include(p => p.Doctor)
                .Include(p => p.HealthProfile)
                .Include(p => p.Mother)
                .FirstOrDefaultAsync(m => m.PrenatalId == id);
            if (prenatal1 == null)
            {
                return NotFound();
            }

            return View(prenatal1);
        }

        public async Task<IActionResult> allDetails(int id)
        {
            var prenatal = await _context.Prenatals
                .Include(p => p.PrenatalVisits)
                .Include(p => p.Mother)
                .FirstOrDefaultAsync(p => p.PrenatalId == id);

            if (prenatal == null)
            {
                return NotFound();
            }

            return View(prenatal);
        }




        // POST: Prenatal1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.



       


        private bool Prenatal1Exists(int id)
        {
          return (_context.Prenatals?.Any(e => e.PrenatalId == id)).GetValueOrDefault();
        }
    }
}
