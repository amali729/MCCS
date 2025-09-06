using System;
using System.Collections.Generic;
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
    public class Users1Controller : Controller
    {
        private readonly MCCS1Context _context;

        public Users1Controller(MCCS1Context context)
        {
            _context = context;
        }

        // GET: Users1
        public async Task<IActionResult> Index()
        {
            var mccsContext = _context.Users.Include(u => u.Admin);
            return View(await mccsContext.ToListAsync());
        }

        public IActionResult DetailsWithMother()
        {

            return View();
        }


        //get
        public IActionResult EditWithMother(int id)
        {
            var user = _context.Users.FirstOrDefault(u => u.UsersId == id);
            var mother = _context.Mothers.FirstOrDefault(m => m.UsersId == id);

            if (user == null || mother == null)
                return NotFound();

            var viewModel = new UserMotherViewModel
            {
                FName = user.Fname,
                MName = user.Mname,
                LName = user.Lname,
                Age = user.Age,
                Streate = user.Street,
                City = user.City,
                PhoneNumber = user.Phone,

                PreviousBirths = mother.PreviousBirths,
                NumerOfChildren = mother.NumberOfBirths,
            };

            return View(viewModel);
        }

        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditWithMother(int id, UserMotherViewModel model)
        {
            var user = _context.Users.FirstOrDefault(u => u.UsersId == id);
            var mother = _context.Mothers.FirstOrDefault(m => m.UsersId == id);

            if (user == null || mother == null)
                return NotFound();

            if (ModelState.IsValid)
            {
                user.Fname = model.FName;
                user.Mname = model.MName;
                user.Lname = model.LName;
                user.Age = model.Age;
                user.Street = model.Streate;
                user.City = model.City;
                user.Phone = model.PhoneNumber;

                mother.PreviousBirths = model.PreviousBirths;
                mother.NumberOfBirths = model.NumerOfChildren;

                _context.SaveChanges();
                return RedirectToAction("DetailsWithMother", new { id });
            }

            return View(model);
        }




        // GET: Users1/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var users1 = await _context.Users
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(m => m.UsersId == id);
            if (users1 == null)
            {
                return NotFound();
            }

            return View(users1);
        }

        // GET: Users1/Create
        public IActionResult Create()
        {
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId");
            return View();
        }

        // POST: Users1/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("UsersId,Fname,Mname,Lname,Sex,Age,Images,DateOfBirth,Phone,Street,City,Country,AdminId,UserName,Password,State,UserRule")] Users1 users1)
        {
            if (ModelState.IsValid)
            {
                _context.Add(users1);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId", users1.AdminId);
            return View(users1);
        }

        // GET: Users1/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var users1 = await _context.Users.FindAsync(id);
            if (users1 == null)
            {
                return NotFound();
            }
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId", users1.AdminId);
            return View(users1);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("UsersId,Fname,Mname,Lname,Sex,Age,Images,DateOfBirth,Phone,Street,City,Country,AdminId,UserName,Password,State,UserRule")] Users1 users1)
        {
            if (id != users1.UsersId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(users1);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!Users1Exists(users1.UsersId))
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
            ViewData["AdminId"] = new SelectList(_context.Admins, "AdminId", "AdminId", users1.AdminId);
            return View(users1);
        }

        // GET: Users1/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Users == null)
            {
                return NotFound();
            }

            var users1 = await _context.Users
                .Include(u => u.Admin)
                .FirstOrDefaultAsync(m => m.UsersId == id);
            if (users1 == null)
            {
                return NotFound();
            }

            return View(users1);
        }

        // POST: Users1/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Users == null)
            {
                return Problem("Entity set 'MccsContext.Users'  is null.");
            }
            var users1 = await _context.Users.FindAsync(id);
            if (users1 != null)
            {
                _context.Users.Remove(users1);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool Users1Exists(int id)
        {
          return (_context.Users?.Any(e => e.UsersId == id)).GetValueOrDefault();
        }
    }
}
