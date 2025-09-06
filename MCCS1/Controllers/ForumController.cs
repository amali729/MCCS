//using MCCS1.Data;
//using MCCS1.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.EntityFrameworkCore;

//namespace MCCS1.Controllers
//{
//    public class ForumController : Controller
//    {
//        private readonly MCCS1Context _context;
//        private readonly IWebHostEnvironment _env;

//        public ForumController(MCCS1Context context, IWebHostEnvironment env)
//        {
//            _context = context;
//            _env = env;
//        }

//        public IActionResult Index()
//        {
//            var posts = _context.ForumPosts
//    .Include(p => p.Mother)
//        .ThenInclude(m => m.Users) // هذه هي النقطة المهمة
//    .Include(p => p.ForumReplies)
//    .Include(p => p.ForumLikes)
//    .OrderByDescending(p => p.CreatedAt)
//    .ToList();


//            return View(posts);
//        }

//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        [HttpPost]
//        public async Task<IActionResult> Create(IFormFile? Attachment, string Content)
//        {
//            var motherId = HttpContext.Session.GetInt32("MotherId");
//            if (motherId == null) return RedirectToAction("Login", "Account");

//            string? filePath = null;
//            if (Attachment != null && Attachment.Length > 0)
//            {
//                var fileName = $"{Guid.NewGuid()}_{Attachment.FileName}";
//                var uploadPath = Path.Combine(_env.WebRootPath, "uploads", fileName);
//                Directory.CreateDirectory(Path.GetDirectoryName(uploadPath)!);
//                using (var stream = new FileStream(uploadPath, FileMode.Create))
//                {
//                    await Attachment.CopyToAsync(stream);
//                }
//                filePath = "/uploads/" + fileName;
//            }

//            var post = new ForumPost
//            {
//                MotherId = motherId.Value,
//                Content = Content,
//                AttachmentPath = filePath,
//                CreatedAt = DateTime.Now
//            };

//            _context.ForumPosts.Add(post);
//            await _context.SaveChangesAsync();

//            return RedirectToAction("Index");
//        }

//        [HttpPost]
//        public async Task<IActionResult> AddReply(int postId, string replyContent)
//        {
//            var motherId = HttpContext.Session.GetInt32("MotherId");
//            if (motherId == null) return Unauthorized();

//            var reply = new ForumReply
//            {
//                ForumPostId = postId,
//                MotherId = motherId.Value,
//                ReplyContent = replyContent,
//                RepliedAt = DateTime.Now
//            };

//            _context.ForumReplies.Add(reply);
//            await _context.SaveChangesAsync();

//            return RedirectToAction("Index");
//        }

//        [HttpPost]
//        public async Task<IActionResult> Like(int postId)
//        {
//            var motherId = HttpContext.Session.GetInt32("MotherId");
//            if (motherId == null) return Unauthorized();

//            var alreadyLiked = _context.ForumLikes.Any(l => l.ForumPostId == postId && l.MotherId == motherId);
//            if (!alreadyLiked)
//            {
//                _context.ForumLikes.Add(new ForumLike
//                {
//                    ForumPostId = postId,
//                    MotherId = motherId.Value
//                });
//                await _context.SaveChangesAsync();
//            }

//            return RedirectToAction("Index");
//        }
//    }
//}



using MCCS1.Data;
using MCCS1.Models;
using MCCS1.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace MCCS1.Controllers
{
    public class ForumController : Controller
    {
        private readonly LocalForumService _localService;
        private readonly MCCS1Context _context;
        private readonly IWebHostEnvironment _env;

        public ForumController(LocalForumService localService, MCCS1Context context, IWebHostEnvironment env)
        {
            _localService = localService;
            _context = context;
            _env = env;
        }

        public IActionResult Index()
        {
            var posts = _localService.GetPosts();

            foreach (var post in posts)
            {
                // جلب بيانات الأم من قاعدة البيانات
                post.Mother = _context.Mothers
                    .Include(m => m.Users)
                    .FirstOrDefault(m => m.MotherId == post.MotherId);

                // الردود
                post.ForumReplies = _localService.GetReplies()
                    .Where(r => r.ForumPostId == post.ForumPostId)
                    .ToList();

                foreach (var reply in post.ForumReplies)
                {
                    reply.Mother = _context.Mothers
                        .Include(m => m.Users)
                        .FirstOrDefault(m => m.MotherId == reply.MotherId);
                }

                // الإعجابات
                post.ForumLikes = _localService.GetLikes()
                    .Where(l => l.ForumPostId == post.ForumPostId)
                    .ToList();
            }

            return View(posts.OrderByDescending(p => p.CreatedAt).ToList());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(IFormFile? Attachment, string Content)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId") ?? 1;

            string? filePath = null;
            if (Attachment != null && Attachment.Length > 0)
            {
                var fileName = $"{Guid.NewGuid()}_{Attachment.FileName}";
                var uploadDir = Path.Combine(_env.WebRootPath, "uploads");
                Directory.CreateDirectory(uploadDir);

                var uploadPath = Path.Combine(uploadDir, fileName);
                using var stream = new FileStream(uploadPath, FileMode.Create);
                await Attachment.CopyToAsync(stream);
                filePath = "/uploads/" + fileName;
            }

            var post = new ForumPost
            {
                MotherId = motherId,
                Content = Content,
                AttachmentPath = filePath,
                CreatedAt = DateTime.Now
            };

            _localService.SavePost(post);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult AddReply(int postId, string replyContent)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId") ?? 1;

            var reply = new ForumReply
            {
                ForumPostId = postId,
                MotherId = motherId,
                ReplyContent = replyContent,
                RepliedAt = DateTime.Now
            };

            _localService.SaveReply(reply);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Like(int postId)
        {
            var motherId = HttpContext.Session.GetInt32("MotherId") ?? 1;

            var like = new ForumLike
            {
                ForumPostId = postId,
                MotherId = motherId
            };

            _localService.SaveLike(like);
            return RedirectToAction("Index");
        }
    }
}
