using MCCS1.Models;

namespace MCCS1.ViewModels
{
    public class ScheduleSlotViewModel
    {
        public int ScheduleId { get; set; }
        public TimeSpan StartTime { get; set; } // وقت الموعد
        public bool IsAvailable { get; set; }   // حالة الموعد
    }


    public class ScheduleDayViewModel
    {
        public DateTime Date { get; set; }
        public List<ScheduleSlotViewModel> MorningSlots { get; set; } = new();
        public List<ScheduleSlotViewModel> EveningSlots { get; set; } = new();
    }

}
