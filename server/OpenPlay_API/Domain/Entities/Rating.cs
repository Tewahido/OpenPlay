using System;
using System.Collections.Generic;

namespace OpenPlay_API.Domain.Entities;

public partial class Rating
{
    public Guid RatingId { get; set; }

    public int Rating1 { get; set; }

    public Guid UserId { get; set; }

    public Guid GamePlayerId { get; set; }

    public virtual GamePlayer GamePlayer { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
