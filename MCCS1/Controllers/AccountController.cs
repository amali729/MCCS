using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MCCS1.Data;
using MCCS1.Models;
using MCCS1.ViewModels;
using System.IO;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using System;
using BCrypt.Net;

using Microsoft.CodeAnalysis.Scripting;

namespace MCCS1.Controllers
{
    [Route("Account/[action]")]
    public class AccountController : Controller
    {
        private readonly MCCS1Context _context;
        private readonly IEmailService _emailService;

        public AccountController(MCCS1Context context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public IActionResult Login() => View();

        public IActionResult Register()
        {
            ModelState.Clear();
            return View(new RegisterViewModel());
        }
        [HttpPost]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            if (_context.Users.Any(u => u.Email == model.Email))
            {
                ModelState.AddModelError("Email", "هذا البريد الإلكتروني مستخدم مسبقاً.");
                return View(model);
            }

            string imagePath = "/images/default-user.jpg";
            if (model.Image != null && model.Image.Length > 0)
            {
                var fileName = Path.GetFileName(model.Image.FileName);
                var uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", fileName);
                Directory.CreateDirectory(Path.GetDirectoryName(uploadPath)!);
                using (var stream = new FileStream(uploadPath, FileMode.Create))
                    await model.Image.CopyToAsync(stream);
                imagePath = $"/images/{fileName}";
            }

            var today = DateOnly.FromDateTime(DateTime.Today);
            var age = today.Year - model.DateOfBirth.Year;
            if (model.DateOfBirth > today.AddYears(-age))
                age--;

            var user = new User
            {
                Fname = model.Fname,
                Mname = model.Mname,
                Lname = model.Lname,
                Sex = "أنثى",
                Age = age,
                DateOfBirth = model.DateOfBirth,
                Phone = model.Phone,
                Email = model.Email,
                Street = model.Street,
                City = model.City,
                Country = model.Country,
                State = model.State,
                AdminId = 11,
                UserRule = model.UserRule,
                UserName = model.UserName,
                Password = new PasswordHasher<User>().HashPassword(null, model.Password),
                Images = imagePath,
                Created = today
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            // انشاء رمز التحقق
            var token = Guid.NewGuid().ToString();
            var expiry = DateTime.Now.AddHours(24);

            var emailVerification = new EmailVerification
            {
                UserId = user.UsersId,
                Token = token,
                ExpiryTime = expiry,
                IsConfirmed = false
            };

            _context.EmailVerifications.Add(emailVerification);
            await _context.SaveChangesAsync();

            // ارسال ايميل
            var confirmLink = Url.Action("ConfirmEmail", "Account", new { token }, Request.Scheme);
            await _emailService.SendEmailAsync(user.Email, "تأكيد بريدك الإلكتروني",
                $"<p>مرحباً {user.Fname}</p><p>اضغط هنا لتأكيد بريدك:</p><p><a href='{confirmLink}'>تأكيد البريد</a></p>");

            TempData["Message"] = "تم إنشاء الحساب بنجاح، تحقق من بريدك الإلكتروني.";
            return RedirectToAction("EmailConfirmationNotice");
        }


        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string token)
        {
            var verification = await _context.EmailVerifications.FirstOrDefaultAsync(e => e.Token == token);

            if (verification == null || verification.ExpiryTime < DateTime.Now)
            {
                ViewBag.Token = token;
                ViewBag.Message = "رابط التحقق غير صالح أو منتهي 😔";
                return View("ConfirmEmailFailed");
            }

            verification.IsConfirmed = true;
            _context.EmailVerifications.Update(verification);
            await _context.SaveChangesAsync();

            TempData["Message"] = "تم تأكيد البريد بنجاح، الرجاء استكمال بيانات الأم.";
            return RedirectToAction("CreateMother", new { userId = verification.UserId });
        }


        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);

            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.UserName == model.UserName);
            if (user == null)
            {
                ModelState.AddModelError("", "اسم المستخدم أو كلمة المرور غير صحيحة.");
                return View(model);
            }

            // تحقق من حالة الحظر (محاولات تسجيل الدخول)
            var failedAttempts = HttpContext.Session.GetInt32("FailedLoginAttempts") ?? 0;
            var lockoutEndString = HttpContext.Session.GetString("LockoutEnd");
            if (!string.IsNullOrEmpty(lockoutEndString))
            {
                var lockoutEnd = DateTime.Parse(lockoutEndString);
                if (lockoutEnd > DateTime.Now)
                {
                    var remaining = (int)(lockoutEnd - DateTime.Now).TotalMinutes;
                    return RedirectToAction("Blocked", new { minutes = remaining });
                }
            }

            // التحقق من كلمة المرور
            var passwordVerificationResult = new PasswordHasher<User>().VerifyHashedPassword(null, user.Password, model.Password);
            if (passwordVerificationResult == PasswordVerificationResult.Failed)
            {
                failedAttempts++;
                HttpContext.Session.SetInt32("FailedLoginAttempts", failedAttempts);

                if (failedAttempts >= 5)
                {
                    var lockUntil = DateTime.Now.AddMinutes(30);
                    HttpContext.Session.SetString("LockoutEnd", lockUntil.ToString());
                    return RedirectToAction("Blocked", new { minutes = 30 });
                }
                else
                {
                    ModelState.AddModelError("", $"اسم المستخدم أو كلمة المرور غير صحيحة. المحاولة {failedAttempts} من 5");
                    return View(model);
                }
            }

            // تأكيد الإيميل
            // الأم فقط يلزمها التحقق من الإيميل
            if (user.UserRule == "Mother")
            {
                var emailVerification = await _context.EmailVerifications.FirstOrDefaultAsync(e => e.UserId == user.UsersId);
                if (emailVerification == null || !emailVerification.IsConfirmed)
                {
                    ViewData["UnconfirmedEmail"] = user.Email;

                    ModelState.AddModelError("", "يجب تأكيد بريدك الإلكتروني أولاً قبل تسجيل الدخول.");
                    return View(model);
                }
            }


            // تسجيل الدخول ناجح - تصفير محاولات الحظر
            HttpContext.Session.Remove("FailedLoginAttempts");
            HttpContext.Session.Remove("LockoutEnd");

            // تخزين بيانات الجلسة
            HttpContext.Session.SetInt32("UserId", user.UsersId);
            HttpContext.Session.SetString("FullName", $"{user.Fname} {user.Mname} {user.Lname}");
            HttpContext.Session.SetString("UserRule", user.UserRule);
            if (user.UserRule == "Mother")
            {
                var mother = await _context.Mothers.FirstOrDefaultAsync(m => m.UsersId == user.UsersId);
                if (mother != null)
                {
                    HttpContext.Session.SetInt32("MotherId", mother.MotherId);
                }
            }
            // إعداد Claims
            var claims = new[]
            {
                new Claim(ClaimTypes.Name, user.UserName),
                new Claim(ClaimTypes.Role, user.UserRule),
                new Claim("UserId", user.UsersId.ToString()),
                new Claim(ClaimTypes.NameIdentifier, user.UsersId.ToString())
            };

            var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var principal = new ClaimsPrincipal(identity);
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            // توجيه المستخدم بعد تسجيل الدخول
            if (user.UsersId == 42)
            {
                return RedirectToAction("Index", "Admin", new { area = "AdminDashboard" });
            }
            else if (user.UserRule == "Mother")
            {
                var doctor3 = _context.Doctors
                    .Include(d => d.TypeOfDoctor)
                    .FirstOrDefault(d => d.UsersId == user.UsersId);

                if (doctor3 != null)
                {
                    HttpContext.Session.SetString("UserType", "Doctor");
                    HttpContext.Session.SetInt32("DoctorId", doctor3.DoctorId);

                    var type = doctor3.TypeOfDoctor.TypeOfDoctor1;

                    // حفظ نوع الدكتور في السيشن أيضًا لاستخدامه في الـ View
                    HttpContext.Session.SetString("DoctorType", type);

                    if (type == "د. نساء وولادة")
                    {
                        return RedirectToAction("ControlPannel", "Doctor");
                    }
                    else if (type == "د. تطعيم الأطفال")
                    {
                        return RedirectToAction("ControlVaccPannel", "Doctor");
                    }
                    else
                    {
                        ViewBag.ErrorMessage = "نوع الدكتور غير معروف.";
                        return View("Login");
                    }
                }


                ViewBag.ErrorMessage = "لم يتم العثور على معلومات الدكتور.";
                return View("Login");
            }
            else if (user.UserRule == "Doctor")
            {
                return RedirectToAction("HealthStatisticsReport", "Doctor");
            }
            else if (user.UserRule == "LabSpecialist")
            {
                return RedirectToAction("Index", "Lab", new { area = "LabDashboard" });
            }
            else
            {
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult Blocked(int minutes)
        {
            if (minutes <= 0) minutes = 30;
            ViewBag.MinutesLeft = minutes;
            return View();
        }

        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction("Login");
        }

        // GET: CreateMother - تعبئة بيانات الأم
        [HttpGet]
        public IActionResult CreateMother(int userId)
        {
            var model = new MotherViewModel
            {
                Users_ID = userId
            };
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> CreateMother(MotherViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var healthProfile = new HealthProfile
            {
                // بيانات افتراضية، ممكن تتركها فاضية
            };

            _context.HealthProfiles.Add(healthProfile);
            await _context.SaveChangesAsync();

            var mother = new Mother
            {
                NumberOfBirths = model.NumberOfBirths,
                PreviousBirths = model.PreviousBirths,
                FormerHealthFacility = model.FormerHealthFacility,
                UsersId = model.Users_ID,
                HealthProfileId = healthProfile.HealthProfileId
            };

            _context.Mothers.Add(mother);
            await _context.SaveChangesAsync();

            // بعد ما تنتهي يرجع Login
            TempData["Message"] = "تم استكمال بيانات الأم بنجاح، يمكنك تسجيل الدخول الآن.";
            return RedirectToAction("Login");
        }

        // GET: صفحة إعلام تأكيد البريد
        [HttpGet]
        public IActionResult EmailConfirmationNotice()
        {
            return View();
        }
        [HttpGet]
        public IActionResult EmailConfirmationFailed()
        {
            return View();
        }

        [HttpGet]
        public IActionResult EmailConfirmationSuccess()
        {
            return View();
        }

        [HttpGet]
        public async Task<IActionResult> ResendConfirmationEmail(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Message"] = "لا يمكن إعادة إرسال التحقق لأن البريد مفقود.";
                return RedirectToAction("Register");
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                TempData["Message"] = "لم يتم العثور على مستخدم بهذا البريد الإلكتروني.";
                return RedirectToAction("Register");
            }

            // جلب التحقق القديم
            var emailVerification = await _context.EmailVerifications.FirstOrDefaultAsync(e => e.UserId == user.UsersId);

            if (emailVerification == null)
            {
                // إذا ما في تحقق سابق، انشئ واحد جديد
                emailVerification = new EmailVerification
                {
                    UserId = user.UsersId,
                    Token = Guid.NewGuid().ToString(),
                    ExpiryTime = DateTime.Now.AddHours(24),
                    IsConfirmed = false
                };
                _context.EmailVerifications.Add(emailVerification);
            }
            else
            {
                // تجديد بيانات التحقق القديم
                emailVerification.Token = Guid.NewGuid().ToString();
                emailVerification.ExpiryTime = DateTime.Now.AddHours(24);
                emailVerification.IsConfirmed = false;
                _context.EmailVerifications.Update(emailVerification);
            }

            await _context.SaveChangesAsync();

            // إرسال الإيميل
            var confirmLink = Url.Action("ConfirmEmail", "Account", new { token = emailVerification.Token }, Request.Scheme);
            await _emailService.SendEmailAsync(user.Email, "إعادة إرسال تأكيد البريد الإلكتروني",
                $"<p>مرحباً {user.Fname}</p><p>اضغط هنا لتأكيد بريدك:</p><p><a href='{confirmLink}'>تأكيد البريد</a></p>");

            TempData["Message"] = "تم إعادة إرسال رابط التحقق بنجاح، الرجاء التحقق من بريدك الإلكتروني.";
            return RedirectToAction("Login");
        }
        [HttpGet]
        public IActionResult ForgotPassword()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ForgotPassword(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                TempData["Message"] = "الرجاء إدخال بريدك الإلكتروني.";
                return View();
            }

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
            {
                TempData["Message"] = "البريد الإلكتروني غير مسجل.";
                return View();
            }

            // إنشاء رمز إعادة تعيين
            var token = Guid.NewGuid().ToString();

            // احفظه في جدول منفصل أو في جدول موجود عندك
            var resetPassword = new PasswordReset
            {
                UserId = user.UsersId,
                Token = token,
                ExpiryTime = DateTime.Now.AddHours(2)
            };
            _context.PasswordResets.Add(resetPassword);
            await _context.SaveChangesAsync();

            // رابط التعيين
            var resetLink = Url.Action("ResetPassword", "Account", new { token = token }, Request.Scheme);

            // إرسال الإيميل
            await _emailService.SendEmailAsync(email, "إعادة تعيين كلمة المرور",
                $"<p>مرحباً {user.Fname}</p><p>اضغط هنا لإعادة تعيين كلمة المرور:</p><a href='{resetLink}'>إعادة التعيين</a>");

            TempData["Message"] = "تم إرسال رابط إعادة التعيين إلى بريدك الإلكتروني.";
            return RedirectToAction("ForgotPassword");
        }
        [HttpGet]
        public async Task<IActionResult> ResetPassword(string token)
        {
            var resetEntry = await _context.PasswordResets.FirstOrDefaultAsync(r => r.Token == token && r.ExpiryTime > DateTime.Now);
            if (resetEntry == null)
            {
                TempData["Message"] = "الرابط غير صالح أو منتهي.";
                return RedirectToAction("ForgotPassword");
            }

            ViewBag.Token = token;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string token, string newPassword)
        {
            var resetEntry = await _context.PasswordResets.FirstOrDefaultAsync(r => r.Token == token && r.ExpiryTime > DateTime.Now);
            if (resetEntry == null)
            {
                TempData["Message"] = "الرابط غير صالح أو منتهي.";
                return RedirectToAction("ForgotPassword");
            }

            var user = await _context.Users.FindAsync(resetEntry.UserId);
            if (user == null)
            {
                TempData["Message"] = "المستخدم غير موجود.";
                return RedirectToAction("ForgotPassword");
            }

            user.Password = BCrypt.Net.BCrypt.HashPassword(newPassword);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            TempData["Message"] = "تم تحديث كلمة المرور بنجاح.";
            return RedirectToAction("Login");
        }

    }
}
