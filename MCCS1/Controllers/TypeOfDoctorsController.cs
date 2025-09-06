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
    public class TypeOfDoctorsController : Controller
    {
        private readonly MCCS1Context _context;

        public TypeOfDoctorsController(MCCS1Context context)
        {
            _context = context;
        }

        // GET: TypeOfDoctors
        public async Task<IActionResult> Index()
        {
              return _context.TypeOfDoctors != null ? 
                          View(await _context.TypeOfDoctors.ToListAsync()) :
                          Problem("Entity set 'MCCS1Context.TypeOfDoctors'  is null.");
        }

        // GET: TypeOfDoctors/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.TypeOfDoctors == null)
            {
                return NotFound();
            }

            var typeOfDoctor = await _context.TypeOfDoctors
                .FirstOrDefaultAsync(m => m.TypeOfDoctorId == id);
            if (typeOfDoctor == null)
            {
                return NotFound();
            }

            return View(typeOfDoctor);
        }

        // GET: TypeOfDoctors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: TypeOfDoctors/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("TypeOfDoctorId,TypeOfDoctor1")] TypeOfDoctor typeOfDoctor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(typeOfDoctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(typeOfDoctor);
        }

        // GET: TypeOfDoctors/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.TypeOfDoctors == null)
            {
                return NotFound();
            }

            var typeOfDoctor = await _context.TypeOfDoctors.FindAsync(id);
            if (typeOfDoctor == null)
            {
                return NotFound();
            }
            return View(typeOfDoctor);
        }

        // POST: TypeOfDoctors/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("TypeOfDoctorId,TypeOfDoctor1")] TypeOfDoctor typeOfDoctor)
        {
            if (id != typeOfDoctor.TypeOfDoctorId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(typeOfDoctor);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!TypeOfDoctorExists(typeOfDoctor.TypeOfDoctorId))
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
            return View(typeOfDoctor);
        }

        // GET: TypeOfDoctors/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.TypeOfDoctors == null)
            {
                return NotFound();
            }

            var typeOfDoctor = await _context.TypeOfDoctors
                .FirstOrDefaultAsync(m => m.TypeOfDoctorId == id);
            if (typeOfDoctor == null)
            {
                return NotFound();
            }

            return View(typeOfDoctor);
        }

        // POST: TypeOfDoctors/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.TypeOfDoctors == null)
            {
                return Problem("Entity set 'MCCS1Context.TypeOfDoctors'  is null.");
            }
            var typeOfDoctor = await _context.TypeOfDoctors.FindAsync(id);
            if (typeOfDoctor != null)
            {
                _context.TypeOfDoctors.Remove(typeOfDoctor);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool TypeOfDoctorExists(int id)
        {
          return (_context.TypeOfDoctors?.Any(e => e.TypeOfDoctorId == id)).GetValueOrDefault();
        }
    }
}
