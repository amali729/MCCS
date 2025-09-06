
using MCCS1.Data;
using MCCS1.Hubs;
using MCCS1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

public class MessageController : Controller
{
    private readonly MCCS1Context _context;

    public MessageController(MCCS1Context context)
    {
        _context = context;
    }

    // عرض الرسائل بين المستخدمين
    public IActionResult Chat(int receiverId)
    {
        int? senderId = HttpContext.Session.GetInt32("UserId");
        if (senderId == null) return RedirectToAction("Login", "Account");

        var dbMessages = _context.Messages
            .Where(m => (m.SenderId == senderId && m.ReceiverId == receiverId) ||
                        (m.SenderId == receiverId && m.ReceiverId == senderId))
            .ToList();

        var localMessages = LoadLocalMessages(senderId.Value, receiverId);

        var allMessages = dbMessages.Concat(localMessages)
            .OrderBy(m => m.SentAt)
            .ToList();

        ViewBag.ReceiverId = receiverId;

        // حدد الرسائل التي استلمها المستخدم ولم تُقرأ بعد
        var unreadMessages = dbMessages
            .Where(m => m.ReceiverId == senderId && !m.IsRead)
            .ToList();

        foreach (var m in unreadMessages)
        {
            m.IsRead = true; // تم القراءة

            SaveMessageLocally(m);      // حفظ محليًا
            _context.Messages.Remove(m); // حذف من قاعدة البيانات
        }

        _context.SaveChanges();

        return View(allMessages);
    }

 

    private List<Message> LoadLocalMessages(int userId, int otherUserId)
    {
        var localMessages = new List<Message>();
        var directory = Path.Combine(Directory.GetCurrentDirectory(), "LocalStorage");
        if (!Directory.Exists(directory)) return localMessages;

        var files = Directory.GetFiles(directory, "message_*.json");
        foreach (var file in files)
        {
            var json = System.IO.File.ReadAllText(file);
            var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json); // ✨ JsonElement

            int senderId = data["SenderId"].GetInt32();
            int receiverId = data["ReceiverId"].GetInt32();

            if ((senderId == userId && receiverId == otherUserId) ||
                (senderId == otherUserId && receiverId == userId))
            {
                var message = new Message
                {
                    MessageId = data["MessageId"].GetInt32(),
                    SenderId = senderId,
                    ReceiverId = receiverId,
                    Content = data.ContainsKey("Content") ? data["Content"].GetString() : null,
                    AudioFilePath = data.ContainsKey("AudioFilePath") ? data["AudioFilePath"].GetString() : null,
                    ImagePath = data.ContainsKey("ImagePath") ? data["ImagePath"].GetString() : null,
                    SentAt = data["SentAt"].GetDateTime(),
                    IsRead = data.ContainsKey("IsRead") && data["IsRead"].ValueKind == JsonValueKind.True
                };

                localMessages.Add(message);
            }
        }

        return localMessages;
    }



    [HttpPost]
    public async Task<IActionResult> SendAudio(int receiverId, IFormFile audioFile)
    {
        int? senderId = HttpContext.Session.GetInt32("UserId");
        if (senderId == null || audioFile == null || audioFile.Length == 0)
            return BadRequest();

        var fileName = $"{Guid.NewGuid()}{Path.GetExtension(audioFile.FileName)}";
        var path = Path.Combine("wwwroot/audio", fileName);
        using (var stream = new FileStream(path, FileMode.Create))
        {
            await audioFile.CopyToAsync(stream);
        }

        var message = new Message
        {
            SenderId = senderId.Value,
            ReceiverId = receiverId,
            AudioFilePath = "/audio/" + fileName,
            Content = "",
            SentAt = DateTime.Now,
            IsRead = false
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return RedirectToAction("Chat", new { receiverId });
    }

    [HttpPost]
    public IActionResult SendMessage(int receiverId, string content)
    {
        int? senderId = HttpContext.Session.GetInt32("UserId");
        if (senderId == null || string.IsNullOrWhiteSpace(content)) return BadRequest();

        var message = new Message
        {
            SenderId = senderId.Value,
            ReceiverId = receiverId,
            Content = content,
            SentAt = DateTime.Now,
            IsRead = false
        };

        _context.Messages.Add(message);
        _context.SaveChanges();

        return RedirectToAction("Chat", new { receiverId });
    }

    [HttpPost]
    public async Task<IActionResult> MarkAudioAsReadAndRemove(int id)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized();

        var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == id && m.AudioFilePath != null && m.ReceiverId == userId);
        if (message == null) return NotFound();

        SaveMessageLocally(message);

        var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", message.AudioFilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
        }

        _context.Messages.Remove(message);
        await _context.SaveChangesAsync();

        return Ok();
    }
    private void SaveMessageLocally(Message message)
    {
        var localStoragePath = Path.Combine(Directory.GetCurrentDirectory(), "LocalStorage");
        if (!Directory.Exists(localStoragePath))
            Directory.CreateDirectory(localStoragePath);

        string filePath = Path.Combine(localStoragePath, $"message_{message.MessageId}.json");

        var messageData = new
        {
            message.MessageId,
            message.SenderId,
            message.ReceiverId,
            message.Content,
            message.AudioFilePath,
            message.ImagePath,
            message.SentAt,
            message.IsRead // ✨ ضروري
        };

        string json = JsonSerializer.Serialize(messageData, new JsonSerializerOptions { WriteIndented = true });
        System.IO.File.WriteAllText(filePath, json);
    }



    public IActionResult DoctorsList()
    {
        int? motherId = HttpContext.Session.GetInt32("MotherId");
        if (motherId == null) return RedirectToAction("Login", "Account");

        var treatedDoctorIds = _context.AppointmentBookings
            .Where(a => a.MotherId == motherId)
            .Select(a => a.DoctorId)
            .Distinct()
            .ToList();

        var doctors = _context.Doctors
            .Where(d => treatedDoctorIds.Contains(d.DoctorId))
            .Include(d => d.Users)
            .Include(d => d.TypeOfDoctor)
            .ToList();

        var doctorTypes = _context.TypeOfDoctors.ToList();
        ViewBag.DoctorTypes = doctorTypes;

        return View(doctors);
    }



    public IActionResult TreatedMothers(string? search)
    {
        int? doctorId = HttpContext.Session.GetInt32("DoctorId");
        if (doctorId == null)
            return RedirectToAction("Login", "Account");

        var query = _context.AppointmentBookings
            .Where(a => a.DoctorId == doctorId)
            .Select(a => a.Mother)
            .Distinct()
            .Include(m => m.Users)
            .AsQueryable();

        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(m => (m.Users.Fname + " " + m.Users.Lname).Contains(search));
        }

        var mothers = query.ToList();

        return View(mothers);
    }


    [HttpPost]
    public IActionResult EditMessage([FromBody] EditMessageDto dto)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        var message = _context.Messages.FirstOrDefault(m => m.MessageId == dto.Id && m.SenderId == userId);
        if (message == null) return NotFound();

        message.Content = dto.NewContent;
        _context.SaveChanges();

        return Ok();
    }

    [HttpPost]
    public IActionResult DeleteMessage([FromBody] DeleteMessageDto dto)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        var message = _context.Messages.FirstOrDefault(m => m.MessageId == dto.Id && m.SenderId == userId);
        if (message == null) return NotFound();

        _context.Messages.Remove(message);
        _context.SaveChanges();

        return Ok();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteAudioMessage([FromBody] DeleteMessageDto dto)
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null) return Unauthorized();

        var message = await _context.Messages.FirstOrDefaultAsync(m => m.MessageId == dto.Id && m.SenderId == userId);
        if (message == null) return NotFound();

        if (!string.IsNullOrEmpty(message.AudioFilePath))
        {
            var fullPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", message.AudioFilePath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        _context.Messages.Remove(message);
        await _context.SaveChangesAsync();

        return Ok();
    }

    public async Task<IActionResult> Unread()
    {
        int? userId = HttpContext.Session.GetInt32("UserId");
        if (userId == null)
            return RedirectToAction("Login", "Account");

        var unreadMessages = await _context.Messages
            .Include(m => m.Sender)
            .Where(m => m.ReceiverId == userId && !m.IsRead)
            .OrderByDescending(m => m.MessageId)
            .ToListAsync();

        return View(unreadMessages);
    }

    public class EditMessageDto
    {
        public int Id { get; set; }
        public string NewContent { get; set; }
    }

    public class DeleteMessageDto
    {
        public int Id { get; set; }
    }



    [HttpPost]
    public async Task<IActionResult> SendImage(int receiverId, IFormFile imageFile)
    {
        int? senderId = HttpContext.Session.GetInt32("UserId");
        if (senderId == null || imageFile == null || imageFile.Length == 0)
            return BadRequest();

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var ext = Path.GetExtension(imageFile.FileName).ToLower();

        if (!allowedExtensions.Contains(ext))
            return BadRequest("صيغة غير مدعومة");

        var fileName = $"{Guid.NewGuid()}{ext}";
        var savePath = Path.Combine("wwwroot/images/messages", fileName);

        Directory.CreateDirectory(Path.GetDirectoryName(savePath)!); // تأكد من وجود المجلد
        using (var stream = new FileStream(savePath, FileMode.Create))
        {
            await imageFile.CopyToAsync(stream);
        }

        var message = new Message
        {
            SenderId = senderId.Value,
            ReceiverId = receiverId,
            Content = "", // أو "صورة مرفقة"
            ImagePath = "/images/messages/" + fileName,
            SentAt = DateTime.Now,
            IsRead = false
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        return RedirectToAction("Chat", new { receiverId });
    }




    [HttpPost]
    public IActionResult EditLocalMessage([FromBody] EditMessageDto dto)
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "LocalStorage", $"message_{dto.Id}.json");

        if (!System.IO.File.Exists(filePath))
            return NotFound("الملف غير موجود");

        var json = System.IO.File.ReadAllText(filePath);
        var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);

        data["Content"] = JsonDocument.Parse($"\"{dto.NewContent}\"").RootElement;

        string newJson = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
        System.IO.File.WriteAllText(filePath, newJson);

        return Ok("تم تعديل الرسالة المحلية.");
    }



    [HttpPost]
    public IActionResult DeleteLocalMessage([FromBody] DeleteMessageDto dto)
    {
        var filePath = Path.Combine(Directory.GetCurrentDirectory(), "LocalStorage", $"message_{dto.Id}.json");

        if (!System.IO.File.Exists(filePath))
            return NotFound("الملف غير موجود");

        System.IO.File.Delete(filePath);

        return Ok("تم حذف الرسالة المحلية.");
    }
    [HttpPost]
    public IActionResult DeleteLocalMedia([FromBody] DeleteMessageDto dto)
    {
        var jsonPath = Path.Combine(Directory.GetCurrentDirectory(), "LocalStorage", $"message_{dto.Id}.json");

        if (!System.IO.File.Exists(jsonPath))
            return NotFound("الملف غير موجود");

        var json = System.IO.File.ReadAllText(jsonPath);
        var data = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(json);

        // حذف الصورة إذا وُجدت
        if (data.TryGetValue("ImagePath", out var imgPathElement) && imgPathElement.ValueKind == JsonValueKind.String)
        {
            var imgPath = imgPathElement.GetString();
            var fullImgPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", imgPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullImgPath))
                System.IO.File.Delete(fullImgPath);
        }

        // حذف الصوت إذا وُجد
        if (data.TryGetValue("AudioFilePath", out var audioPathElement) && audioPathElement.ValueKind == JsonValueKind.String)
        {
            var audioPath = audioPathElement.GetString();
            var fullAudioPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", audioPath.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
            if (System.IO.File.Exists(fullAudioPath))
                System.IO.File.Delete(fullAudioPath);
        }

        // حذف ملف JSON نفسه
        System.IO.File.Delete(jsonPath);

        return Ok("تم حذف الوسائط والرسالة بنجاح.");
    }


}



