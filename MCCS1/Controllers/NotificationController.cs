using MCCS1;
using MCCS1.Data;
using MCCS1.Models;
using MCCS1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Controllers
{
    public class NotificationController : Controller
    {
        private readonly MCCS1Context _context;

        public NotificationController(MCCS1Context context)
        {
            _context = context;
        }

        public IActionResult MyNotifications()
        {

            var motherId = HttpContext.Session.GetInt32("MotherId");
            if (motherId == null)
                return RedirectToAction("Login", "Account");

            var notifications = _context.Notifications
                .Where(n => n.MotherId == motherId)
                .OrderByDescending(n => n.Date)
                .ToList();

            return View(notifications);
        }

        // يمكن استخدام هذا لعرض عدد الإشعارات الغير مقروءة
        public IActionResult NotificationCount()
        {
            var motherId = HttpContext.Session.GetInt32("MotherId");
            var count = _context.Notifications
                .Count(n => n.MotherId == motherId && n.State == "unread");

            return Json(count);
        }


        [HttpPost]
        public async Task<IActionResult> MarkAsRead(int id, [FromServices] IHubContext<NotificationHub> hubContext)
        {
            var notification = await _context.Notifications.FirstOrDefaultAsync(n => n.NotificationsId == id);
            if (notification != null && notification.State == "unread")
            {
                notification.State = "read";
                await _context.SaveChangesAsync();

                // أرسل التحديث لكل العملاء لتحديث العدّاد في الواجهة
                await hubContext.Clients.All.SendAsync("ReceiveNotification");
            }
            return Ok();
        }


    }
}