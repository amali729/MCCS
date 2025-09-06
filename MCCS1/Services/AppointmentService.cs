using MCCS1.Data;
using MCCS1.Models;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Services
{
    public class AppointmentService
    {
        private readonly MCCS1Context _context;

        public AppointmentService(MCCS1Context context)
        {
            _context = context;
        }

        public async Task<bool> IsDoctorAvailableAsync(int doctorId, DateTime date)
        {
            // السماح فقط بـ 5 أيام عمل في الأسبوع (الأحد إلى الخميس)
            var dayOfWeek = date.DayOfWeek;
            //if (dayOfWeek == DayOfWeek.Friday || dayOfWeek == DayOfWeek.Saturday)
            //{
            //    return false; // لا يُسمح بالحجز في يوم عطلة
            //}

            // التحقق من عدد الحجوزات الفعلية لهذا اليوم
            var appointmentCount = await _context.AppointmentBookings
                .Where(a => a.DoctorId == doctorId && a.AppointmentDate.Date == date.Date && a.IsBooked)
                .CountAsync();

            // الحد الأقصى 10 حجوزات يومياً
            return appointmentCount < 1;
        }

        public async Task CreateNotificationAsync(string content, string title, int doctorId)
        {
            var notification = new Notification
            {
                Content = content,
                Title = title,
                Date = DateTime.Now,
                Type = "alert",
                State = "unread",
                DoctorId = doctorId
            };
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> CancelDoctorScheduleAsync(int scheduleId, int doctorId)
        {
            var schedule = await _context.DoctorSchedules1s
                .FirstOrDefaultAsync(s => s.ScheduleId == scheduleId && s.DoctorId == doctorId);

            if (schedule == null)
                return false;

            _context.DoctorSchedules1s.Remove(schedule);
            await _context.SaveChangesAsync();
            return true;
        }

    }
}
