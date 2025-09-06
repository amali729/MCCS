using MCCS1.Data;
using MCCS1.Models;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Services
{
    public class DoctorScheduleGeneratorService
    {
        private readonly MCCS1Context _context;

        public DoctorScheduleGeneratorService(MCCS1Context context)
        {
            _context = context;
        }

        //public async Task GenerateWeeklySchedulesAsync()
        //{
        //    var today = DateTime.Today;
        //    var nextWeekStart = today.AddDays(7 - (int)today.DayOfWeek + (int)DayOfWeek.Sunday);

        //    var doctors = await _context.Doctors.ToListAsync();
        //    var shiftPeriods = await _context.ShiftPeriods.ToListAsync();

        //    foreach (var doctor in doctors)
        //    {
        //        for (int i = 0; i < 6; i++) // من الأحد إلى الجمعة
        //        {
        //            var date = nextWeekStart.AddDays(i);

        //            foreach (var shift in shiftPeriods)
        //            {
        //                if (shift.StartHour.HasValue)
        //                {
        //                    var startTime = new DateTime(
        //                        date.Year,
        //                        date.Month,
        //                        date.Day,
        //                        shift.StartHour.Value.Hour,
        //                        shift.StartHour.Value.Minute,
        //                        0
        //                    );

        //                    bool exists = await _context.DoctorSchedules1s
        //                        .AnyAsync(s => s.DoctorId == doctor.DoctorId &&
        //                                       s.StartTime == startTime &&
        //                                       s.ShiftPeriodId == shift.Id);

        //                    if (!exists)
        //                    {
        //                        _context.DoctorSchedules1s.Add(new DoctorSchedules1
        //                        {
        //                            DoctorId = doctor.DoctorId,
        //                            StartTime = startTime,
        //                            IsAvailable = true,
        //                            ShiftPeriodId = shift.Id
        //                        });
        //                    }
        //                }
        //            }
        //        }
        //    }

        //    await _context.SaveChangesAsync();
        //}

        public async Task GenerateWeeklySchedulesAsync()
        {
            var today = DateTime.Today;
            var nextWeekStart = today.AddDays(7 - (int)today.DayOfWeek + (int)DayOfWeek.Sunday);

            var doctors = await _context.Doctors.ToListAsync();

            foreach (var doctor in doctors)
            {
                for (int i = 0; i < 6; i++) // من الأحد إلى الجمعة
                {
                    var date = nextWeekStart.AddDays(i);

                    // الفترات الثابتة
                    var morningStart = new DateTime(date.Year, date.Month, date.Day, 8, 0, 0); // صباحاً يبدأ من الساعة 8
                    var morningEnd = new DateTime(date.Year, date.Month, date.Day, 13, 0, 0);   // صباحاً ينتهي الساعة 1 ظهراً

                    var eveningStart = new DateTime(date.Year, date.Month, date.Day, 16, 0, 0);  // مساءً يبدأ من الساعة 4
                    var eveningEnd = new DateTime(date.Year, date.Month, date.Day, 22, 0, 0);   // مساءً ينتهي الساعة 10

                    // إضافة فترة صباحية
                    bool morningExists = await _context.DoctorSchedules1s
                        .AnyAsync(s => s.DoctorId == doctor.DoctorId && s.StartTime == morningStart);

                    if (!morningExists)
                    {
                        _context.DoctorSchedules1s.Add(new DoctorSchedules1
                        {
                            DoctorId = doctor.DoctorId,
                            StartTime = morningStart,
                            IsAvailable = true,
                            ShiftPeriodId = 1 // صباح
                        });
                    }

                    // إضافة فترة مسائية
                    bool eveningExists = await _context.DoctorSchedules1s
                        .AnyAsync(s => s.DoctorId == doctor.DoctorId && s.StartTime == eveningStart);

                    if (!eveningExists)
                    {
                        _context.DoctorSchedules1s.Add(new DoctorSchedules1
                        {
                            DoctorId = doctor.DoctorId,
                            StartTime = eveningStart,
                            IsAvailable = true,
                            ShiftPeriodId = 2 // مساء
                        });
                    }
                }
            }

            await _context.SaveChangesAsync();
        }

    }
}
