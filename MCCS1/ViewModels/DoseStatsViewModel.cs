using System.ComponentModel.DataAnnotations;

namespace MCCS1.ViewModels
{
    public class DoseStatsViewModel
    {
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int TodayCount { get; set; } // من Dose1s
        public int ThisMonthCount { get; set; } // من Dose1s
        public int ThisYearCount { get; set; } // من Dose1s
        public int FilteredCount { get; set; } // من Dose1s
        public string ReportTitle { get; set; }

        // **الخصائص الجديدة لإحصائيات VaccinationCart1**
        public int VaccinationCartTodayCount { get; set; }
        public int VaccinationCartThisMonthCount { get; set; }
        public int VaccinationCartThisYearCount { get; set; }
        public int VaccinationCartFilteredCount { get; set; }
    }
}
