using MCCS1.Models;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations; // تأكد من وجود هذه المكتبة

namespace MCCS1.ViewModels
{
    public class DoctorPatientReportViewModel
    {
        [Display(Name = "اسم الطبيب")] // لتسمية حقل اختيار الطبيب في الواجهة
        public int? DoctorId { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "من تاريخ")]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "إلى تاريخ")]
        public DateTime? EndDate { get; set; }

        public List<SelectListItem> AvailableDoctors { get; set; } = new();
        public int CompletedAppointmentsCount { get; set; } // Add this line


        // ** تم تغيير هذه الخاصية لتعكس فكرة الكروت الإحصائية بدلاً من قائمة مفصلة **
        // هذا يمكن أن يكون عدد المرضى الكلي، أو إذا أردت إحصائيات أكثر تفصيلاً مثل عدد المرضى الجدد
        public int TotalPatients { get; set; }

        // إذا أردت كروت إحصائية إضافية (مثلاً، عدد المرضى حسب نوع الموعد، أو الحالة) يمكنك إضافة Dictionary هنا
        // على سبيل المثال: public Dictionary<string, int>? PatientCountsByStatus { get; set; }

        [Display(Name = "اسم التقرير")] // حقل جديد لتسمية التقرير عند التصدير
        public string? ReportName { get; set; }

        // هذا لحفظ اسم الطبيب المعروض بعد الفلترة لكي يظهر في الملخص و PDF
        public string? DoctorName { get; set; }

        // قائمة المواعيد المفلتة التي ستعرض في الجدول (إذا قررت الإبقاء على الجدول التفصيلي)
        public List<AppointmentBooking> FilteredAppointments { get; set; } = new();
    }

    // يمكن الإبقاء على هذه الفئة إذا كنت تحتاجها لأغراض أخرى، ولكنها ليست ضرورية للتقرير الحالي بنفس التصميم الجديد
    // public class MotherAppointmentInfo
    // {
    //     public string FullName { get; set; }
    //     public DateTime AppointmentDate { get; set; }
    // }
}