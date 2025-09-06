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
    public class AdvicesController : Controller
    {
        private readonly MCCS1Context _context;

        public AdvicesController(MCCS1Context context)
        {
            _context = context;
        }

        // GET: Advices
        public async Task<IActionResult> Index()
        {
            var MCCS1Context = _context.Advices.Include(a => a.Doctor);
            return View(await MCCS1Context.ToListAsync());
        }

        // GET: Advices/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Advices == null)
            {
                return NotFound();
            }

            var advice = await _context.Advices
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(m => m.AdvicesId == id);
            if (advice == null)
            {
                return NotFound();
            }

            return View(advice);
        }

        // GET: Advices/Create
        public IActionResult Create()
        {
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "DoctorId", "DoctorId");
            return View();
        }

        // POST: Advices/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("AdvicesId,Content,Title,Images,Date,DoctorId")] Advice advice)
        {
            if (ModelState.IsValid)
            {
                _context.Add(advice);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "DoctorId", "DoctorId", advice.DoctorId);
            return View(advice);
        }

        // GET: Advices/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Advices == null)
            {
                return NotFound();
            }

            var advice = await _context.Advices.FindAsync(id);
            if (advice == null)
            {
                return NotFound();
            }
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "DoctorId", "DoctorId", advice.DoctorId);
            return View(advice);
        }

        [HttpPost]
        public JsonResult UpdateRating([FromBody] RatingUpdateModel model)
        {
            var advice = _context.Advices.FirstOrDefault(a => a.AdvicesId == model.AdviceId);
            if (advice != null)
            {
                advice.Rating = model.Rating;
                _context.SaveChanges();
                return Json(new { success = true });
            }
            return Json(new { success = false });
        }



        // POST: Advices/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("AdvicesId,Content,Title,Images,Date,DoctorId")] Advice advice)
        {
            if (id != advice.AdvicesId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(advice);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!AdviceExists(advice.AdvicesId))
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
            ViewData["DoctorId"] = new SelectList(_context.Doctors, "DoctorId", "DoctorId", advice.DoctorId);
            return View(advice);
        }

        // GET: Advices/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Advices == null)
            {
                return NotFound();
            }

            var advice = await _context.Advices
                .Include(a => a.Doctor)
                .FirstOrDefaultAsync(m => m.AdvicesId == id);
            if (advice == null)
            {
                return NotFound();
            }

            return View(advice);
        }

        // POST: Advices/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Advices == null)
            {
                return Problem("Entity set 'MCCS1Context.Advices'  is null.");
            }
            var advice = await _context.Advices.FindAsync(id);
            if (advice != null)
            {
                _context.Advices.Remove(advice);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool AdviceExists(int id)
        {
          return (_context.Advices?.Any(e => e.AdvicesId == id)).GetValueOrDefault();
        }
    }
}


public class RatingUpdateModel
{
    public int AdviceId { get; set; }
    public int Rating { get; set; }
}
