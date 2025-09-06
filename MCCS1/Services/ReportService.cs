using MCCS1.Models;
using System.Text.Json;

namespace MCCS1.Services
{
    public class ReportService
    {
        //private readonly string _filePath;
        //private readonly IWebHostEnvironment _env;

        //public ReportService(IWebHostEnvironment env)
        //{
        //    _env = env;
        //    _filePath = Path.Combine(_env.ContentRootPath, "App_Data", "reports.json");
        //}

        //public List<ReportEntry> GetAllReports()
        //{
        //    if (!File.Exists(_filePath))
        //        return new List<ReportEntry>();

        //    var json = File.ReadAllText(_filePath);
        //    return JsonSerializer.Deserialize<List<ReportEntry>>(json) ?? new List<ReportEntry>();
        //}

        //public void AddReport(ReportEntry newReport)
        //{
        //    var reports = GetAllReports();
        //    newReport.Id = reports.Count == 0 ? 1 : reports.Max(r => r.Id) + 1;
        //    reports.Add(newReport);

        //    var json = JsonSerializer.Serialize(reports, new JsonSerializerOptions { WriteIndented = true });
        //    File.WriteAllText(_filePath, json);
        //}
    }
}
