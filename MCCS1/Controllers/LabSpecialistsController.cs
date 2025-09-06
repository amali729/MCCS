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
using Microsoft.AspNetCore.Identity;

namespace MCCS1.Controllers
{
    public class LabSpecialistsController : Controller
    {
        private readonly MCCS1Context _context;
        private readonly IWebHostEnvironment _env;


        public LabSpecialistsController(MCCS1Context context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        // GET: LabSpecialists
        public async Task<IActionResult> Index()
        {
            var MCCS1Context = _context.LabSpecialists.Include(l => l.Users);
            return View(await MCCS1Context.ToListAsync());
        }


        [HttpGet]

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(RegisterLabViewModel vm)
        {
            if (!ModelState.IsValid)
                return View(vm);

            string fileName = "default.png";
            if (vm.Image != null)
            {
                string uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                fileName = Guid.NewGuid().ToString() + "_" + vm.Image.FileName;
                string filePath = Path.Combine(uploadsFolder, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await vm.Image.CopyToAsync(stream);
                }
            }

            var user = new User
            {
                Fname = vm.Fname!,
                Mname = vm.Mname ?? "",
                Lname = vm.Lname!,
                Sex = vm.Sex!,
                DateOfBirth = vm.DateOfBirth,
                Age = DateTime.Now.Year - vm.DateOfBirth.Year,
                Phone = vm.Phone,
                Email = vm.Email!,
                Street = vm.Street!,
                City = vm.City!,
                Country = vm.Country!,
                Images = fileName,
                AdminId = 11,
                UserName = vm.UserName!,
                State = vm.State,
                UserRule = vm.UserRule,
                Created = DateOnly.FromDateTime(DateTime.Now)
            };

            // ✅ تشفير كلمة المرور
            var passwordHasher = new PasswordHasher<User>();
            user.Password = passwordHasher.HashPassword(user, vm.Password!);

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var lab = new LabSpecialist
            {
                UsersId = user.UsersId
            };

            _context.LabSpecialists.Add(lab);
            await _context.SaveChangesAsync();
            HttpContext.Session.SetInt32("LabSpecialistId", lab.LabSpecialistId);

            return RedirectToAction("Index", "MedicalTests");
        }


    }
}

