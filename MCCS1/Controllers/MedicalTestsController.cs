using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data;
using MCCS1.Models;

namespace MCCS1.Controllers
{
    public class MedicalTestsController : Controller
    {
        private readonly MCCS1Context _context;

        public MedicalTestsController(MCCS1Context context)
        {
            _context = context;
        }

        // GET: MedicalTests
        public async Task<IActionResult> Index()
        {
            var mCCS1Context = _context.MedicalTests.Include(m => m.HealthProfile).Include(m => m.LabSpecialist);
            return View(await mCCS1Context.ToListAsync());
        }

        // GET: MedicalTests/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalTest = await _context.MedicalTests
                .Include(m => m.HealthProfile)
                .Include(m => m.LabSpecialist)
                .FirstOrDefaultAsync(m => m.MedicalTestId == id);
            if (medicalTest == null)
            {
                return NotFound();
            }

            return View(medicalTest);
        }
        [HttpGet]
        public IActionResult Create()
        {
            int? labId = HttpContext.Session.GetInt32("LabSpecialistId");
            if (labId == null)
            {
                return RedirectToAction("Create", "LabSpecialists");
            }

            ViewBag.HealthProfiles = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId");

            var model = new MedicalTest
            {
                LabSpecialistId = labId.Value,
                Date = DateTime.Now
            };

            return View(model);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicalTest model)
        {
            int? labId = HttpContext.Session.GetInt32("LabSpecialistId");
            if (labId == null)
            {
                return RedirectToAction("Create", "LabSpecialists");
            }

            model.LabSpecialistId = labId.Value;

            if (!ModelState.IsValid)
            {
                ViewBag.HealthProfiles = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId");
                return View(model);
            }

            _context.MedicalTests.Add(model);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تمت إضافة الفحص الطبي بنجاح.";
            return RedirectToAction("Index", "MedicalTests");
        }



        // GET: MedicalTests/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalTest = await _context.MedicalTests.FindAsync(id);
            if (medicalTest == null)
            {
                return NotFound();
            }
            ViewData["HealthProfileId"] = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId", medicalTest.HealthProfileId);
            ViewData["LabSpecialistId"] = new SelectList(_context.LabSpecialists, "LabSpecialistId", "LabSpecialistId", medicalTest.LabSpecialistId);
            return View(medicalTest);
        }

        // POST: MedicalTests/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MedicalTestId,ExaminationType,Date,Result,MeasruingUnit,LabSpecialistId,HealthProfileId")] MedicalTest medicalTest)
        {
            if (id != medicalTest.MedicalTestId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicalTest);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicalTestExists(medicalTest.MedicalTestId))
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
            ViewData["HealthProfileId"] = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId", medicalTest.HealthProfileId);
            ViewData["LabSpecialistId"] = new SelectList(_context.LabSpecialists, "LabSpecialistId", "LabSpecialistId", medicalTest.LabSpecialistId);
            return View(medicalTest);
        }

        // GET: MedicalTests/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicalTest = await _context.MedicalTests
                .Include(m => m.HealthProfile)
                .Include(m => m.LabSpecialist)
                .FirstOrDefaultAsync(m => m.MedicalTestId == id);
            if (medicalTest == null)
            {
                return NotFound();
            }

            return View(medicalTest);
        }

        // POST: MedicalTests/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicalTest = await _context.MedicalTests.FindAsync(id);
            if (medicalTest != null)
            {
                _context.MedicalTests.Remove(medicalTest);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedicalTestExists(int id)
        {
            return _context.MedicalTests.Any(e => e.MedicalTestId == id);
        }
    }
}
