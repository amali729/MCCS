using MCCS1.Data;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Services
{

    public class NotificationBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<NotificationBackgroundService> _logger;

        public NotificationBackgroundService(IServiceProvider serviceProvider, ILogger<NotificationBackgroundService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var dbContext = scope.ServiceProvider.GetRequiredService<MCCS1Context>();
                    var hubContext = scope.ServiceProvider.GetRequiredService<IHubContext<NotificationHub>>();
                    var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();

                    var today = DateTime.Today;

                    // ✅ إشعارات اكتمال الحجوزات (كما هو)
                    var doctorAppointments = await dbContext.AppointmentBookings
                        .Where(a => a.AppointmentDate.Date == today && a.IsBooked)
                        .GroupBy(a => a.DoctorId)
                        .ToListAsync();

                    foreach (var group in doctorAppointments)
                    {
                        int doctorId = group.Key;
                        int count = group.Count();

                        if (count >= 10)
                        {
                            var doctor = await dbContext.Doctors
                                .Include(d => d.Users)
                                .FirstOrDefaultAsync(d => d.DoctorId == doctorId);

                            var mothers = await dbContext.Mothers
                                .Include(m => m.Users)
                                .Where(m => dbContext.AppointmentBookings
                                    .Any(a => a.MotherId == m.MotherId &&
                                              a.DoctorId == doctorId &&
                                              a.AppointmentDate.Date == today &&
                                              a.IsBooked))
                                .ToListAsync();

                            foreach (var mother in mothers)
                            {
                                var fullName = $"{mother.Users.Fname} {mother.Users.Mname} {mother.Users.Lname}";
                                var doctorName = $"{doctor.Users.Fname} {doctor.Users.Lname}";
                                var userIdStr = mother.UsersId.ToString();

                                await hubContext.Clients.User(userIdStr)
                                    .SendAsync("ReceiveNotification", $"عزيزتي {fullName}، نود إعلامك بأن عدد الحجوزات للطبيب {doctorName} اليوم مكتمل.");

                                if (!string.IsNullOrEmpty(mother.Users.Email))
                                {
                                    await emailService.SendEmailAsync(
                                        mother.Users.Email,
                                        "اكتمال حجوزات الطبيب اليوم",
                                        $"مرحباً {fullName},<br>نود إعلامك بأنه تم اكتمال عدد الحجوزات للطبيب {doctorName} في تاريخ {today:yyyy/MM/dd}."
                                    );
                                }
                            }
                        }
                    }

                    // ✅ تذكير بالموعد قبل يوم
                    var tomorrow = today.AddDays(1);

                    var reminders = await dbContext.AppointmentBookings
                        .Include(a => a.Mother).ThenInclude(m => m.Users)
                        .Include(a => a.Doctor).ThenInclude(d => d.Users)
                        .Where(a => a.AppointmentDate.Date == tomorrow && a.IsBooked)
                        .ToListAsync();


                    foreach (var appointment in reminders)
                    {
                        var mother = appointment.Mother;
                        var doctor = appointment.Doctor;

                        var fullName = $"{mother.Users.Fname} {mother.Users.Mname} {mother.Users.Lname}";
                        var doctorName = $"{doctor.Users.Fname} {doctor.Users.Lname}";
                        var userIdStr = mother.UsersId.ToString();

                        await hubContext.Clients.User(userIdStr)
                            .SendAsync("ReceiveNotification", $"تذكير: لديك موعد غدًا مع الطبيب {doctorName}.");

                        if (!string.IsNullOrEmpty(mother.Users.Email))
                        {
                            await emailService.SendEmailAsync(
                                mother.Users.Email,
                                "تذكير بموعد غدًا",
                                $@"عزيزتي {fullName}،<br>
                            هذا تذكير بأن لديك موعدًا مع الطبيب <b>{doctorName}</b> غدًا بتاريخ <b>{appointment.AppointmentDate:yyyy-MM-dd}</b>.<br><br>
                            يرجى التواجد في الوقت المحدد.<br>
                            بالتوفيق."
                            );
                        }
                    }

                }

                await Task.Delay(TimeSpan.FromMinutes(1), stoppingToken);
            }
        }
    }

    public class NotificationHub : Hub
    {
    }

}
