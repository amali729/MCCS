using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using MCCS1.Models;
using MCCS1.Data;
using Microsoft.AspNetCore.Identity;
using MCCS1.ViewModels;

namespace MCCS1.Controllers
{
    public class MothersController : Controller
    {
        private readonly MCCS1Context _context;

        public MothersController(MCCS1Context context)
        {
            _context = context;
        }

        // GET: Mothers
        public async Task<IActionResult> Index()
        {
            var mccsContext = _context.Mothers.Include(m => m.HealthProfile).Include(m => m.Users);
            return View(await mccsContext.ToListAsync());
        }

        // GET: Mothers/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _context.Mothers == null)
            {
                return NotFound();
            }

            var mother = await _context.Mothers
                .Include(m => m.HealthProfile)
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.MotherId == id);
            if (mother == null)
            {
                return NotFound();
            }

            return View(mother);
        }

        // GET: Mothers/Create
        public IActionResult Create()
        {
            ViewData["HealthProfileId"] = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId");
            ViewData["UsersId"] = new SelectList(_context.Users1s, "UsersId", "UsersId");
            return View();
        }

        // POST: Mothers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("MotherId,NumberOfBirths,PreviousBirths,UsersId,FormerHealthFacility,HealthProfileId")] Mother mother)
        {
            if (ModelState.IsValid)
            {
                _context.Add(mother);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["HealthProfileId"] = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId", mother.HealthProfileId);
            ViewData["UsersId"] = new SelectList(_context.Users1s, "UsersId", "UsersId", mother.UsersId);
            return View(mother);
        }

        // GET: Mothers/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _context.Mothers == null)
            {
                return NotFound();
            }

            var mother = await _context.Mothers.FindAsync(id);
            if (mother == null)
            {
                return NotFound();
            }
            ViewData["HealthProfileId"] = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId", mother.HealthProfileId);
            ViewData["UsersId"] = new SelectList(_context.Users1s, "UsersId", "UsersId", mother.UsersId);
            return View(mother);
        }

        // POST: Mothers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("MotherId,NumberOfBirths,PreviousBirths,UsersId,FormerHealthFacility,HealthProfileId")] Mother mother)
        {
            if (id != mother.MotherId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(mother);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MotherExists(mother.MotherId))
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
            ViewData["HealthProfileId"] = new SelectList(_context.HealthProfiles, "HealthProfileId", "HealthProfileId", mother.HealthProfileId);
            ViewData["UsersId"] = new SelectList(_context.Users1s, "UsersId", "UsersId", mother.UsersId);
            return View(mother);
        }

        // GET: Mothers/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null || _context.Mothers == null)
            {
                return NotFound();
            }

            var mother = await _context.Mothers
                .Include(m => m.HealthProfile)
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.MotherId == id);
            if (mother == null)
            {
                return NotFound();
            }

            return View(mother);
        }

        // POST: Mothers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_context.Mothers == null)
            {
                return Problem("Entity set 'MccsContext.Mothers'  is null.");
            }
            var mother = await _context.Mothers.FindAsync(id);
            if (mother != null)
            {
                _context.Mothers.Remove(mother);
            }
            
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MotherExists(int id)
        {
          return (_context.Mothers?.Any(e => e.MotherId == id)).GetValueOrDefault();
        }


        private int CalculateAge(DateOnly dob)
        {
            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - dob.Year;
            if (dob > today.AddYears(-age)) age--;
            return age;
        }


        public async Task<IActionResult> PersonalAccount()
        {
            // Assuming user ID stored in session





            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var mother = await _context.Mothers
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.UsersId == userId.Value);
            if (mother == null)
                return NotFound();

            var vm = new PersonalAccountViewModel
            {
                UsersId = mother.Users.UsersId,
                FullName = $"{mother.Users.Fname} {mother.Users.Mname} {mother.Users.Lname}",

                Sex = mother.Users.Sex,
                Age = mother.Users.Age,
                ImageUrl = mother.Users.Images,
                DateOfBirth = mother.Users.DateOfBirth,
                Phone = mother.Users.Phone.ToString(),
                Email = mother.Users.Email,
                Street = mother.Users.Street,
                City = mother.Users.City,
                Country = mother.Users.Country,
                MotherId = mother.MotherId,
                NumberOfBirths = mother.NumberOfBirths,
                PreviousBirths = mother.PreviousBirths,
                FormerHealthFacility = mother.FormerHealthFacility
            };

            return View(vm);
        }

        [HttpGet]
        public async Task<IActionResult> EditPersonal(int id)
        {
            // جلب البيانات المطلوبة فقط
            var mother = await _context.Mothers
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.MotherId == id);

            if (mother == null)
                return NotFound();

            var vm = new EditPersonalViewModel
            {
                MotherId = mother.MotherId,
                DateOfBirth = mother.Users.DateOfBirth,
                Age = CalculateAge(mother.Users.DateOfBirth),
                UserName = mother.Users.UserName,            // ← هنا

                Email = mother.Users.Email,
                Street = mother.Users.Street,
                City = mother.Users.City,
                Country = mother.Users.Country,
                Phone = mother.Users.Phone,
                NumberOfBirths = mother.NumberOfBirths,
                PreviousBirths = mother.PreviousBirths
            };


            return View(vm);
        }

        // POST: Mothers/EditPersonal/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPersonal(EditPersonalViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // جلب السجّلين
            var mother = await _context.Mothers
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.MotherId == model.MotherId);
            if (mother == null)
                return NotFound();

            // تحديث Users
            mother.Users.UserName = model.UserName;
            mother.Users.DateOfBirth = model.DateOfBirth;
            mother.Users.Age = CalculateAge(model.DateOfBirth);
            mother.Users.Email = model.Email;
            mother.Users.Street = model.Street;
            mother.Users.City = model.City;
            mother.Users.Country = model.Country;
            mother.Users.Phone = model.Phone;


            // تحديث Mother
            mother.NumberOfBirths = model.NumberOfBirths;
            mother.PreviousBirths = model.PreviousBirths;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(PersonalAccount));
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            // اقرأ الـ UserId من الجلسة، لا "UsersId"
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
                return RedirectToAction("Login", "Account");

            var vm = new ChangePasswordViewModel
            {
                UsersId = userId.Value
            };
            return View(vm);


        }

        // POST: Mothers/ChangePassword
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(ChangePasswordViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = await _context.Users.FindAsync(model.UsersId);
            if (user == null)
                return NotFound();

            // فقط حدّث كلمة المرور
            user.Password = new PasswordHasher<User>()
                                .HashPassword(user, model.NewPassword);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "تم تغيير كلمة المرور بنجاح.";
            return RedirectToAction(nameof(PersonalAccount));
        }


    }
}



  