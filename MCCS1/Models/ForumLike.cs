using System;
using System.Collections.Generic;

namespace MCCS1.Models;

public partial class ForumLike
{
    public int ForumLikeId { get; set; }

    public int ForumPostId { get; set; }

    public int MotherId { get; set; }

    public virtual ForumPost ForumPost { get; set; } = null!;

    public virtual Mother Mother { get; set; } = null!;
}
