using MCCS1.Data;
using MCCS1.Models;
using MCCS1.Services;
using MCCS1.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace MCCS1.Controllers
{
    public class BookingController : Controller
    {
        private readonly MCCS1Context _context;
        private readonly AppointmentService _appointmentService;
        private readonly IEmailService _emailService;
        private readonly IHubContext<NotificationHub> _hubContext;

        public BookingController(
            MCCS1Context context,
            AppointmentService appointmentService,
            IEmailService emailService,
            IHubContext<NotificationHub> hubContext)
        {
            _context = context;
            _appointmentService = appointmentService;
            _emailService = emailService;
            _hubContext = hubContext;
        }

        [HttpGet]
        public JsonResult ShouldBookForChild(int typeId)
        {
            var isForChild = _context.TypeOfDoctors
                .Any(t => t.TypeOfDoctorId == typeId && t.TypeOfDoctor1.Contains("تطعيم"));
            return Json(isForChild);
        }

        public IActionResult BookAppointment()
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null)
                return RedirectToAction("Login", "Account");
            var viewModel = new BookAppointmentViewModel
            {
                TypeOfDoctorList = _context.TypeOfDoctors
                    .Select(t => new SelectListItem
                    {
                        Value = t.TypeOfDoctorId.ToString(),
                        Text = t.TypeOfDoctor1
                    }).ToList(),

                DoctorList = new List<SelectListItem>(), // سيتم تعبئتها لاحقًا عبر Ajax
                ChildList = GetChildrenList()
            };

            return View(viewModel);
        }


        [HttpGet]
        public JsonResult GetDoctorsByType(int typeId)
        {
            var doctors = _context.Doctors
                .Where(d => d.TypeOfDoctorId == typeId)
                .Select(d => new SelectListItem
                {
                    Value = d.DoctorId.ToString(),
                    Text = d.Users.Fname // أو أي اسم مناسب
                }).ToList();

            return Json(doctors);
        }

        private List<SelectListItem> GetChildrenList()
        {
            int? motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null) return new List<SelectListItem>();

            return _context.Children
                .Where(c => c.MotherId == motherId)
                .Select(c => new SelectListItem
                {
                    Value = c.ChildId.ToString(),
                    Text = c.Fname
                }).ToList();
        }

        [HttpGet]
        public async Task<IActionResult> GetDoctorAppointmentsAsync(int doctorId, string period = null)
        {
            var schedulesQuery = _context.DoctorSchedules1s
    .Include(s => s.ShiftPeriod)
    .Where(s => s.DoctorId == doctorId);


            // 🔽 فلتر الفترة إذا تم تحديدها
            if (!string.IsNullOrEmpty(period))
            {
                var result = await schedulesQuery.ToListAsync();

                result = result
                    .Where(s => s.ShiftPeriod.Name.Equals(period, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            var schedules = schedulesQuery
                .Select(s => new
                {
                    date = s.StartTime.ToString("yyyy-MM-dd"),
                    startTime = DateTime.Today
    .Add(TimeSpan.Parse(s.ShiftPeriod.StartHour.ToString()))
    .ToString("hh:mm tt", new CultureInfo("ar-EG")),

                    endTime = DateTime.Today
    .Add(TimeSpan.Parse(s.ShiftPeriod.EndHour.ToString()))
    .ToString("hh:mm tt", new CultureInfo("ar-EG")),

                    periodName = s.ShiftPeriod.Name
                })
                .ToList();

            return Json(schedules);
        }
        [HttpPost]
        public async Task<IActionResult> BookAppointment(int doctorId, DateTime appointmentDate, string appointmentTime, int? childId = null)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null)
                return RedirectToAction("Login", "Account");

            if (!TimeSpan.TryParse(appointmentTime, out var parsedTime))
            {
                TempData["Message"] = "الرجاء إدخال وقت صحيح.";
                return RedirectToAction("BookAppointment");
            }

            // دمج التاريخ والوقت
            appointmentDate = appointmentDate.Date + parsedTime;

            if (appointmentDate < new DateTime(1753, 1, 1))
            {
                TempData["Message"] = "التاريخ غير صالح. يجب أن يكون بعد 1/1/1753.";
                return RedirectToAction("BookAppointment");
            }

            if (appointmentDate < DateTime.Now)
            {
                TempData["Message"] = "لا يمكن حجز موعد في وقت مضى.";
                return RedirectToAction("BookAppointment");
            }

            bool alreadyBooked = await _context.AppointmentBookings
                .AnyAsync(a =>
                    a.MotherId == motherId &&
                    a.DoctorId == doctorId &&
                    a.AppointmentDate == appointmentDate &&
                    a.IsBooked);

            if (alreadyBooked)
            {
                TempData["Message"] = "لقد قمتِ بالفعل بحجز موعد مع هذا الطبيب في هذا الوقت.";
                return RedirectToAction("BookAppointment");
            }

            bool available = await _appointmentService.IsDoctorAvailableAsync(doctorId, appointmentDate);
            if (!available)
            {
                await _appointmentService.CreateNotificationAsync(
                    "تم اكتمال عدد الحجوزات لهذا الموعد",
                    "الحجوزات مكتملة",
                    doctorId);

                TempData["Message"] = "عذرًا، لا توجد مواعيد متاحة لهذا الطبيب في هذا الوقت.";
                return RedirectToAction("BookAppointment");
            }

            var booking = new AppointmentBooking
            {
                AppointmentDate = appointmentDate,
                DoctorId = doctorId,
                MotherId = motherId.Value,
                ChildId = (childId == null || childId == 0) ? null : childId,
                IsBooked = true
            };

            _context.AppointmentBookings.Add(booking);
            await _context.SaveChangesAsync();

            var mother = await _context.Mothers
                .Include(m => m.Users)
                .FirstOrDefaultAsync(m => m.MotherId == motherId);

            if (mother != null)
            {
                var email = mother.Users.Email;
                var fullName = $"{mother.Users.Fname} {mother.Users.Mname} {mother.Users.Lname}";

                if (!string.IsNullOrEmpty(email))
                {
                    await _emailService.SendEmailAsync(
                        toEmail: email,
                        subject: "تأكيد حجز موعد",
                        body: $@"
                عزيزتي {fullName}،<br>
                تم حجز موعد مع الطبيب رقم <b>{doctorId}</b> بتاريخ <b>{appointmentDate:yyyy-MM-dd HH:mm}</b>.<br><br>
                سنقوم بإرسال تذكير لكِ قبل الموعد بيوم.<br>
                شكرًا لاستخدامك نظامنا."
                    );
                }
            }

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", "📅 تم حجز موعد جديد");

            TempData["Message"] = "تم حجز الموعد بنجاح!";
            return RedirectToAction("BookAppointment");
        }

        //[HttpPost]
        //public async Task<IActionResult> BookAppointment(int doctorId, DateTime appointmentDate, int? childId = null)
        //{
        //    var motherId = HttpContext.Session.GetInt32("MotherId");
        //    if (motherId == null)
        //        return RedirectToAction("Login", "Account");

        //    if (appointmentDate < new DateTime(1753, 1, 1))
        //    {
        //        TempData["Message"] = "التاريخ غير صالح. يجب أن يكون بعد 1/1/1753.";
        //        return RedirectToAction("BookAppointment");
        //    }
        //    if (appointmentDate.Date < DateTime.Today)
        //    {
        //        TempData["Message"] = "لا يمكن حجز موعد في تاريخ قد مضى.";
        //        return RedirectToAction("BookAppointment");
        //    }
        //    bool alreadyBooked = await _context.AppointmentBookings
        //        .AnyAsync(a =>
        //            a.MotherId == motherId &&
        //            a.DoctorId == doctorId &&
        //            a.AppointmentDate.Date == appointmentDate.Date &&
        //            a.IsBooked);

        //    if (alreadyBooked)
        //    {
        //        TempData["Message"] = "لقد قمتِ بالفعل بحجز موعد مع هذا الطبيب في هذا اليوم.";
        //        return RedirectToAction("BookAppointment");
        //    }

        //    bool available = await _appointmentService.IsDoctorAvailableAsync(doctorId, appointmentDate);
        //    if (!available)
        //    {
        //        await _appointmentService.CreateNotificationAsync(
        //            "تم اكتمال عدد الحجوزات لهذا اليوم",
        //            "الحجوزات مكتملة",
        //            doctorId);

        //        TempData["Message"] = "عذرًا، لا توجد مواعيد متاحة لهذا الطبيب في هذا اليوم.";
        //        return RedirectToAction("BookAppointment");
        //    }

        //    var booking = new AppointmentBooking
        //    {
        //        AppointmentDate = appointmentDate,
        //        DoctorId = doctorId,
        //        MotherId = motherId.Value,
        //        ChildId = (childId == null || childId == 0) ? null : childId,
        //        IsBooked = true
        //    };

        //    _context.AppointmentBookings.Add(booking);
        //    await _context.SaveChangesAsync();

        //    var mother = await _context.Mothers
        //        .Include(m => m.Users)
        //        .FirstOrDefaultAsync(m => m.MotherId == motherId);

        //    if (mother != null)
        //    {
        //        var email = mother.Users.Email;
        //        var fullName = $"{mother.Users.Fname} {mother.Users.Mname} {mother.Users.Lname}";

        //        if (!string.IsNullOrEmpty(email))
        //        {
        //            await _emailService.SendEmailAsync(
        //                toEmail: email,
        //                subject: "تأكيد حجز موعد",
        //                body: $@"
        //            عزيزتي {fullName}،<br>
        //            تم حجز موعد مع الطبيب رقم <b>{doctorId}</b> بتاريخ <b>{appointmentDate:yyyy-MM-dd}</b>.<br><br>
        //            سنقوم بإرسال تذكير لكِ قبل الموعد بيوم.<br>
        //            شكرًا لاستخدامك نظامنا."
        //            );
        //        }
        //    }

        //    await _hubContext.Clients.All.SendAsync("ReceiveNotification", "📅 تم حجز موعد جديد");

        //    TempData["Message"] = "تم حجز الموعد بنجاح!";
        //    return RedirectToAction("BookAppointment");
        //}



        public IActionResult MyAppointments()
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");

            if (motherId == null)
            {
                TempData["Error"] = "لم يتم التعرف على المستخدم. الرجاء تسجيل الدخول.";
                return RedirectToAction("Login", "Account");
            }

            var today = DateTime.Today;

            var appointments = _context.AppointmentBookings
                .Include(a => a.Doctor)
                    .ThenInclude(d => d.Users)
                .Include(a => a.Child)
                .Where(a => a.MotherId == motherId && a.AppointmentDate >= today)
                .ToList();

            return View(appointments);
        }

        //    public IActionResult MyAppointments()
        //    {
        //        var motherId = HttpContext.Session.GetInt32("MotherId");

        //        if (motherId == null)
        //        {
        //            TempData["Error"] = "لم يتم التعرف على المستخدم. الرجاء تسجيل الدخول.";
        //            return RedirectToAction("Login", "Account"); // أو صفحة تسجيل الدخول الخاصة بك
        //        }

        //        var appointments = _context.AppointmentBookings
        //.Include(a => a.Doctor)
        //    .ThenInclude(d => d.Users)
        //.Include(a => a.Child) // <-- تأكد من تضمين الطفل
        //.Where(a => a.MotherId == motherId)
        //.ToList();

        //        return View(appointments);

        //    }

        [HttpGet]
        public IActionResult CancelAppointment(int id)
        {
            var appointment = _context.AppointmentBookings
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Users)
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment == null)
            {
                return NotFound();
            }

            return View(appointment); // يعرض صفحة التأكيد
        }



        [HttpPost]
        public IActionResult CancelAppointmentConfirmed(int id)
        {
            var appointment = _context.AppointmentBookings
                .FirstOrDefault(a => a.AppointmentId == id);

            if (appointment != null)
            {
                var now = DateTime.Now;
                var daysDifference = (appointment.AppointmentDate - now).TotalDays;

                if (daysDifference < 1)
                {
                    TempData["Message"] = "❗ لا يمكن إلغاء الحجز قبل أقل من 24 ساعة من موعد الحجز.";
                    return RedirectToAction("MyAppointments");
                }

                appointment.IsBooked = false;
                _context.Update(appointment);
                _context.SaveChanges();

                TempData["Message"] = "تم إلغاء الحجز بنجاح!";
                return RedirectToAction("MyAppointments");
            }

            return NotFound();
        }



        private List<SelectListItem> GetDoctorTypes()
        {
            return _context.TypeOfDoctors
                .Select(t => new SelectListItem
                {
                    Value = t.TypeOfDoctorId.ToString(),
                    Text = t.TypeOfDoctor1
                }).ToList();
        }
        [HttpGet]
        public JsonResult GetChildrenListForMother()
        {
            int? motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null) return Json(new List<object>());

            var children = _context.Children
                .Where(c => c.MotherId == motherId)
                .Select(c => new
                {
                    value = c.ChildId.ToString(),
                    text = c.Fname
                }).ToList();

            return Json(children);
        }


        private List<SelectListItem> GetChildrenListForMother(int motherId)
        {
            return _context.Children
                .Where(c => c.MotherId == motherId)
                .Select(c => new SelectListItem
                {
                    Value = c.ChildId.ToString(),
                    Text = c.Fname
                }).ToList();
        }

        private int GetCurrentMotherId()
        {
            return HttpContext.Session.GetInt32("MotherId") ?? 0;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId != null)
            {
                var count = _context.Notifications
                    .Count(n => n.MotherId == motherId && n.State == "unread");

                ViewBag.NotificationCount = count;
            }
            base.OnActionExecuting(context);
        }



        [HttpGet]
        public IActionResult EditAppointment(int id)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null) return RedirectToAction("Login", "Account");

            var appointment = _context.AppointmentBookings
                .Include(a => a.Doctor)
                .ThenInclude(d => d.Users)
                .FirstOrDefault(a => a.AppointmentId == id && a.MotherId == motherId);

            if (appointment == null) return NotFound();

            var viewModel = new BookAppointmentViewModel
            {
                AppointmentId = appointment.AppointmentId,
                DoctorId = appointment.DoctorId,
                AppointmentDate = appointment.AppointmentDate,
                ChildId = appointment.ChildId ?? 0,
                TypeOfDoctorId = appointment.Doctor.TypeOfDoctorId,

                TypeOfDoctorList = GetDoctorTypes(),
                DoctorList = _context.Doctors
                    .Where(d => d.TypeOfDoctorId == appointment.Doctor.TypeOfDoctorId)
                    .Select(d => new SelectListItem
                    {
                        Value = d.DoctorId.ToString(),
                        Text = d.Users.Fname
                    }).ToList(),

                ChildList = GetChildrenList()
            };

            return View("BookAppointment", viewModel); // نستخدم نفس الفيو الحالي
        }


        [HttpPost]
        public async Task<IActionResult> EditAppointment(int appointmentId, int doctorId, DateTime appointmentDate, int? childId = null)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null) return RedirectToAction("Login", "Account");

            var appointment = await _context.AppointmentBookings.FindAsync(appointmentId);
            if (appointment == null || appointment.MotherId != motherId) return NotFound();

            // تحقق من التاريخ
            if (appointmentDate < new DateTime(1753, 1, 1))
            {
                TempData["Message"] = "❗ التاريخ غير صالح.";
                return RedirectToAction("EditAppointment", new { id = appointmentId });
            }

            // تحقق من عدم التكرار إلا لو هو نفس الموعد الحالي
            bool alreadyBooked = await _context.AppointmentBookings
                .AnyAsync(a =>
                    a.MotherId == motherId &&
                    a.DoctorId == doctorId &&
                    a.AppointmentDate.Date == appointmentDate.Date &&
                    a.IsBooked &&
                    a.AppointmentId != appointmentId); // استبعاد الموعد الحالي

            if (alreadyBooked)
            {
                TempData["Message"] = "❗ لديكِ بالفعل حجز مع هذا الطبيب في هذا التاريخ.";
                return RedirectToAction("EditAppointment", new { id = appointmentId });
            }

            // تحقق من توفر الطبيب
            bool available = await _appointmentService.IsDoctorAvailableAsync(doctorId, appointmentDate);
            if (!available)
            {
                TempData["Message"] = "❗ لا توجد مواعيد متاحة لهذا الطبيب في هذا اليوم.";
                return RedirectToAction("EditAppointment", new { id = appointmentId });
            }

            // تعديل الحجز
            appointment.DoctorId = doctorId;
            appointment.AppointmentDate = appointmentDate;
            appointment.ChildId = childId == 0 ? null : childId;

            _context.Update(appointment);
            await _context.SaveChangesAsync();

            TempData["Message"] = "✅ تم تعديل الموعد بنجاح.";
            return RedirectToAction("MyAppointments");
        }







        //public IActionResult DoctorAppointments()
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account");

        //    var today = DateTime.Today;

        //    var appointments = _context.AppointmentBookings
        //        .Where(a => a.DoctorId == doctorId.Value && a.AppointmentDate.Date >= today && a.IsBooked)
        //        .Include(a => a.Mother).ThenInclude(m => m.Users)
        //        .Include(a => a.Child)
        //        .ToList();

        //    var schedules = _context.DoctorSchedules1s
        //        .Include(s => s.ShiftPeriod)
        //        .Where(s => s.DoctorId == doctorId.Value)
        //        .ToList();

        //    var viewModel = appointments.Select(a =>
        //    {
        //        var appointmentDate = a.AppointmentDate.Date;
        //        var appointmentTime = a.AppointmentDate.TimeOfDay;

        //        // ابحث عن جدول فيه نفس التاريخ ونفس الفترة الزمنية
        //        var matchingSchedule = schedules.FirstOrDefault(s =>
        //            s.StartTime.Date == appointmentDate &&
        //            s.ShiftPeriod != null &&
        //            s.ShiftPeriod.StartHour.HasValue &&
        //            s.ShiftPeriod.EndHour.HasValue &&
        //            appointmentTime >= s.ShiftPeriod.StartHour.Value.ToTimeSpan() &&
        //            appointmentTime <= s.ShiftPeriod.EndHour.Value.ToTimeSpan());

        //        return new DoctorAppointmentViewModel
        //        {
        //            AppointmentId = a.AppointmentId,
        //            AppointmentDate = a.AppointmentDate,
        //            MotherName = a.Mother.Users.Fname + " " + a.Mother.Users.Lname,
        //            ChildName = a.Child?.Fname,
        //            IsBooked = a.IsBooked,
        //            ShiftPeriodName = matchingSchedule?.ShiftPeriod?.Name ?? "غير محددة"
        //        };
        //    }).ToList();

        //    return View(viewModel);
        //}


        public IActionResult DoctorAppointments()
        {
            var doctorId = HttpContext.Session.GetInt32("DoctorId");
            if (doctorId == null)
                return RedirectToAction("Login", "Account");

            var today = DateTime.Today;

            // جلب المواعيد المحجوزة والطبيعة للفترة القادمة
            var appointments = _context.AppointmentBookings
                .Where(a => a.DoctorId == doctorId.Value && a.AppointmentDate.Date >= today && a.IsBooked)
                .Include(a => a.Mother).ThenInclude(m => m.Users)
                .Include(a => a.Child)
                .ToList();

            // جلب جداول الطبيب مع فترات الشفت المرتبطة
            var schedules = _context.DoctorSchedules1s
                .Include(s => s.ShiftPeriod)
                .Where(s => s.DoctorId == doctorId.Value && s.ShiftPeriod != null)
                .ToList();

            var viewModel = new List<DoctorAppointmentViewModel>();

            foreach (var a in appointments)
            {
                var appointmentDate = a.AppointmentDate.Date;
                var appointmentTime = a.AppointmentDate.TimeOfDay;

                // البحث عن شفت يطابق تاريخ الموعد ووقت الموعد ضمن فترة الشفت
                var matchingSchedule = schedules.FirstOrDefault(s =>
                    s.StartTime.Date == appointmentDate &&
                    s.ShiftPeriod != null &&
                    s.ShiftPeriod.StartHour.HasValue &&
                    s.ShiftPeriod.EndHour.HasValue &&
                    appointmentTime >= s.ShiftPeriod.StartHour.Value.ToTimeSpan() &&
                    appointmentTime <= s.ShiftPeriod.EndHour.Value.ToTimeSpan());

                string shiftPeriodName;

                if (matchingSchedule != null)
                {
                    shiftPeriodName = matchingSchedule.ShiftPeriod.Name;
                    Console.WriteLine($"الموعد {a.AppointmentDate} تم تعيين الفترة: {shiftPeriodName}");
                }
                else
                {
                    shiftPeriodName = "غير محددة";
                    Console.WriteLine($"لم يتم إيجاد فترة مناسبة للموعد {a.AppointmentDate} (وقت: {appointmentTime})");
                    Console.WriteLine("الفترات المتاحة:");
                    foreach (var s in schedules)
                    {
                        Console.WriteLine($"- فترة {s.ShiftPeriod?.Name} تبدأ من {s.ShiftPeriod?.StartHour} إلى {s.ShiftPeriod?.EndHour}");
                    }
                }

                viewModel.Add(new DoctorAppointmentViewModel
                {
                    AppointmentId = a.AppointmentId,
                    AppointmentDate = a.AppointmentDate,
                    MotherName = a.Mother.Users.Fname + " " + a.Mother.Users.Lname,
                    ChildName = a.Child?.Fname,
                    IsBooked = a.IsBooked,
                    ShiftPeriodName = shiftPeriodName
                });
            }

            return View(viewModel);
        }



        TimeSpan? TimeOnlyToTimeSpan(TimeOnly? time)
        {
            if (time == null) return null;
            return new TimeSpan(time.Value.Hour, time.Value.Minute, time.Value.Second);
        }




        //public IActionResult DoctorAppointments()
        //{
        //    var doctorId = HttpContext.Session.GetInt32("DoctorId");
        //    if (doctorId == null)
        //        return RedirectToAction("Login", "Account");

        //    var today = DateTime.Today;

        //    var appointments = _context.AppointmentBookings
        //        .Where(a => a.DoctorId == doctorId.Value && a.AppointmentDate.Date >= today && a.IsBooked)
        //        .Include(a => a.Mother)
        //            .ThenInclude(m => m.Users)
        //        .Include(a => a.Child)
        //        .Include(a => a.Doctor)
        //            .ThenInclude(d => d.DoctorSchedules1s)
        //                .ThenInclude(s => s.ShiftPeriod)
        //        .OrderBy(a => a.AppointmentDate)
        //        .Select(a => new DoctorAppointmentViewModel
        //        {
        //            AppointmentId = a.AppointmentId,
        //            AppointmentDate = a.AppointmentDate,
        //            MotherName = a.Mother.Users.Fname + " " + a.Mother.Users.Lname,
        //            ChildName = a.Child != null ? a.Child.Fname : null,
        //            IsBooked = a.IsBooked,
        //            ShiftPeriodName = _context.DoctorSchedules1s
        //                .Where(s => s.DoctorId == a.DoctorId && s.StartTime.Date == a.AppointmentDate.Date)
        //                .Select(s => s.ShiftPeriod.Name)
        //                .FirstOrDefault()
        //        })
        //        .ToList();

        //    return View(appointments);
        //}


    }

}

