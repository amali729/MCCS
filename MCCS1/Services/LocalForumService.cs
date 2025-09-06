using System.Text.Json;
using MCCS1.Models;

namespace MCCS1.Services
{
    public class LocalForumService
    {
        private readonly string _postsFile;
        private readonly string _repliesFile;
        private readonly string _likesFile;

        public LocalForumService(IWebHostEnvironment env)
        {
            var dataDir = Path.Combine(env.ContentRootPath, "App_Data");
            Directory.CreateDirectory(dataDir);

            _postsFile = Path.Combine(dataDir, "forum-posts.json");
            _repliesFile = Path.Combine(dataDir, "forum-replies.json");
            _likesFile = Path.Combine(dataDir, "forum-likes.json");
        }

        // --- Posts ---
        public List<ForumPost> GetPosts() =>
            ReadFile<List<ForumPost>>(_postsFile) ?? new();

        public void SavePost(ForumPost post)
        {
            var posts = GetPosts();
            post.ForumPostId = posts.Any() ? posts.Max(p => p.ForumPostId) + 1 : 1;
            posts.Add(post);
            WriteFile(_postsFile, posts);
        }

        // --- Replies ---
        public List<ForumReply> GetReplies() =>
            ReadFile<List<ForumReply>>(_repliesFile) ?? new();

        public void SaveReply(ForumReply reply)
        {
            var replies = GetReplies();
            reply.ForumReplyId = replies.Any() ? replies.Max(r => r.ForumReplyId) + 1 : 1;
            replies.Add(reply);
            WriteFile(_repliesFile, replies);
        }

        // --- Likes ---
        public List<ForumLike> GetLikes() =>
            ReadFile<List<ForumLike>>(_likesFile) ?? new();

        public void SaveLike(ForumLike like)
        {
            var likes = GetLikes();
            if (!likes.Any(l => l.ForumPostId == like.ForumPostId && l.MotherId == like.MotherId))
            {
                like.ForumLikeId = likes.Any() ? likes.Max(l => l.ForumLikeId) + 1 : 1;
                likes.Add(like);
                WriteFile(_likesFile, likes);
            }
        }

        // --- Helpers ---
        private T? ReadFile<T>(string path)
        {
            if (!File.Exists(path)) return default;
            var json = File.ReadAllText(path);
            return JsonSerializer.Deserialize<T>(json);
        }

        private void WriteFile<T>(string path, T data)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(data, options);
            File.WriteAllText(path, json);
        }
    }
}
