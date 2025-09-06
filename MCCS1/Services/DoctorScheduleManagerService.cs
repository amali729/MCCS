using MCCS1.Data;

namespace MCCS1.Services
{
    public class DoctorScheduleManagerService
    {
        private readonly MCCS1Context _context;

        public DoctorScheduleManagerService(MCCS1Context context)
        {
            _context = context;
        }

        // إلغاء موعد معين
        public async Task<bool> CancelScheduleAsync(int scheduleId)
        {
            var schedule = await _context.DoctorSchedules1s.FindAsync(scheduleId);
            if (schedule == null) return false;

            _context.DoctorSchedules1s.Remove(schedule);
            await _context.SaveChangesAsync();
            return true;
        }

        // تعديل موعد معين (مثلاً تغيير الوقت)
        public async Task<bool> UpdateScheduleTimeAsync(int scheduleId, DateTime newStartTime)
        {
            var schedule = await _context.DoctorSchedules1s.FindAsync(scheduleId);
            if (schedule == null) return false;

            schedule.StartTime = newStartTime;
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
