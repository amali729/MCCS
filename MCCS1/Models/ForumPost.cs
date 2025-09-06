using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class ForumPost
{
    public int ForumPostId { get; set; }

    public int MotherId { get; set; }

    public string Content { get; set; } = null!;

    public string? AttachmentPath { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<ForumLike> ForumLikes { get; set; } = new List<ForumLike>();

    public virtual ICollection<ForumReply> ForumReplies { get; set; } = new List<ForumReply>();

    public virtual Mother Mother { get; set; } = null!;
}
