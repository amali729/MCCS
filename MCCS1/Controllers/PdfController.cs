/*using Microsoft.AspNetCore.Mvc;
using QuestPDF.Infrastructure;
using MCCS1.Models;
using QuestPDF.Fluent;  // المسار إلى SampleReport

namespace MCCS1.Controllers
{
    [Route("pdf")]
    public class PdfController : Controller
    {
        [HttpGet("generate")]
        public IActionResult GeneratePdf()
        {
            // إنشاء المثيل من نموذج التقرير
            var report = new SampleReport();

            // توليد مصفوفة البايت لملف الـ PDF
            byte[] pdfBytes = report.GeneratePdf();

            // إعادة الملف كرد HTTP
            return File(pdfBytes, "application/pdf", "report.pdf");
        }
    }
}*/