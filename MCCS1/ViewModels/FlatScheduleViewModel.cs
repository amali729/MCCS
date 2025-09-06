namespace MCCS1.ViewModels
{
    public class FlatScheduleViewModel
    {
        public int ScheduleId { get; set; }  // إضافة معرّف الجدول
        public int DoctorId { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public bool IsAvailable { get; set; }
        public int ShiftPeriodId { get; set; } // 1 = صباح، 2 = مساء
    }

}
