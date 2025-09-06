using MCCS1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class AppointmentBookingViewModel
    {
        [Required]
        public int DoctorId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AppointmentDate { get; set; }

        public int? ChildId { get; set; }

        // إضافة Property لتمرير ScheduleId
        public int ScheduleId { get; set; }

        public List<SelectListItem> DoctorList { get; set; }
        public List<SelectListItem> ChildList { get; set; }
    }



}
