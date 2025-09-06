namespace MCCS1.ViewModels
{
    public class DoctorAppointmentViewModel
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string MotherName { get; set; }
        public string? ChildName { get; set; }
        public bool IsBooked { get; set; }
        public string? ShiftPeriodName { get; set; }  // ← الفترة: صباح/مساء

    }

}
