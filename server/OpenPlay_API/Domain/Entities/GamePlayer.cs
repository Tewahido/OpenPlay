using System;
using System.Collections.Generic;

namespace OpenPlay_API.Domain.Entities;

public partial class GamePlayer
{
    public Guid GamePlayerId { get; set; }

    public Guid GameId { get; set; }

    public Guid UserId { get; set; }

    public virtual Game Game { get; set; } = null!;

    public virtual ICollection<Rating> Ratings { get; set; } = new List<Rating>();

    public virtual User User { get; set; } = null!;
}
