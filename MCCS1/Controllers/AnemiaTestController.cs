using MCCS1.Data;
using MCCS1.Models;
using Microsoft.AspNetCore.Mvc;

public class AnemiaTestController : Controller
{
    private readonly MCCS1Context _context;

    public AnemiaTestController(MCCS1Context context)
    {
        _context = context;
    }

    // عرض النموذج
    public IActionResult Create()
    {
        return View();
    }
    public IActionResult Result()
    {
        return View();
    }



    //[HttpPost]
    //public IActionResult Create(AnemiaTest test)
    //{
    //    int? motherId = HttpContext.Session.GetInt32("MotherId");
    //    if (motherId == null)
    //    {
    //        return Json(new { status = "خطأ", message = "الرجاء تسجيل الدخول أولاً." });
    //    }

    //    test.MotherId = motherId.Value;
    //    test.TestDate = DateTime.Now;

    //    string pregnancyStatus = test.PregnancyStatus ?? "غير محدد";
    //    decimal level = test.HemoglobinLevel;
    //    string status;
    //    string recommendation;

    //    if (pregnancyStatus == "حامل")
    //    {
    //        if (level < 11.0m)
    //        {
    //            status = "منخفض";
    //            recommendation = "ينصح بتناول مكملات الحديد واستشارة الطبيب.";
    //        }
    //        else if (level > 14.0m)
    //        {
    //            status = "مرتفع";
    //            recommendation = "قد يشير إلى جفاف، يُنصح بشرب الماء والمتابعة الطبية.";
    //        }
    //        else
    //        {
    //            status = "طبيعي";
    //            recommendation = "لا يوجد ما يدعو للقلق.";
    //        }
    //    }
    //    else
    //    {
    //        if (level < 12.0m)
    //        {
    //            status = "منخفض";
    //            recommendation = "ينصح بتناول أطعمة غنية بالحديد واستشارة الطبيب.";
    //        }
    //        else if (level > 15.5m)
    //        {
    //            status = "مرتفع";
    //            recommendation = "ينصح بعمل فحوصات إضافية للتأكد.";
    //        }
    //        else
    //        {
    //            status = "طبيعي";
    //            recommendation = "القيمة ضمن النطاق الطبيعي.";
    //        }
    //    }

    //    test.ResultStatus = status;
    //    test.Recommendation = recommendation;

    //    _context.AnemiaTests.Add(test);
    //    _context.SaveChanges();

    //    return Json(new
    //    {
    //        status = "نجاح",
    //        message = $"نتيجة الفحص: {status} - {recommendation}"
    //    });
    //}



    public IActionResult History()
    {
        int? motherId = HttpContext.Session.GetInt32("MotherId");
        if (motherId == null) return RedirectToAction("Login", "Account");

        var tests = _context.AnemiaTests
            .Where(a => a.MotherId == motherId)
            .OrderByDescending(a => a.TestDate)
            .ToList();

        return View(tests);
    }
}
