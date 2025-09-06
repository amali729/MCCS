namespace MCCS1.ViewModels
{
    public class HealthStatisticsReportViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        // إحصائيات الزيارات
        public int TotalPrenatalVisits { get; set; }
        public int TotalPostnatalVisits { get; set; }
        public int TotalVaccinations { get; set; }

        // إحصائيات المرضى
        public int TotalPatients { get; set; }
        public int TotalMothers { get; set; }
        public int TotalChildren { get; set; }

        // تفاصيل الأطباء
        public List<DoctorPatientStats> DoctorStats { get; set; } = new List<DoctorPatientStats>();

        // **الخاصية الجديدة المطلوبة: اسم التقرير**
        public string? ReportName { get; set; }
    }

    public class DoctorPatientStats
    {
        public string DoctorName { get; set; }
        public string Specialization { get; set; }
        public int PrenatalPatients { get; set; }
        public int PostnatalPatients { get; set; }
        public int VaccinatedChildren { get; set; }
        public int TotalPatients => PrenatalPatients + PostnatalPatients + VaccinatedChildren;
    }
}