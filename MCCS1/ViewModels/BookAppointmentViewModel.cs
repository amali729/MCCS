using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class BookAppointmentViewModel
    {
        public int? AppointmentId { get; set; }

        [Required]
        public int DoctorId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }
        [Required]
        public int? TypeOfDoctorId { get; set; } // نوع الدكتور
        public int? ChildId { get; set; }

        // إضافة Property لتمرير ScheduleId
        public int ScheduleId { get; set; }

        public List<SelectListItem> DoctorList { get; set; } = new();
        public List<SelectListItem> ChildList { get; set; } = new();
        public List<SelectListItem> TypeOfDoctorList { get; set; } = new();


        // الخصائص الأخرى في الـ ViewModel
        public List<SelectListItem> AvailableTimeSlots { get; set; } = new List<SelectListItem>();

        // إضافات لتخزين قيمة الفترة المختارة
        public string SelectedTimeSlot { get; set; }
    }

}
