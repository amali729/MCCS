namespace MCCS1.ViewModels
{
    public class MotherChildStatsViewModel
    {
        public int MotherCount { get; set; }
        public int ChildCount { get; set; }
        public string AdminName { get; set; }
        public DateTime ReportDate { get; set; } = DateTime.Now;
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public int PrenatalMotherCount { get; set; }
        public int PostnatalMotherCount { get; set; }

        public string ReportName { get; set; }

    }
}
