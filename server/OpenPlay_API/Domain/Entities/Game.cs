using System;
using System.Collections.Generic;

namespace OpenPlay_API.Domain.Entities;

public partial class Game
{
    public Guid GameId { get; set; }

    public Guid MatchFieldId { get; set; }

    public DateTimeOffset DateAndTime { get; set; }

    public virtual ICollection<GamePlayer> GamePlayers { get; set; } = new List<GamePlayer>();

    public virtual MatchField MatchField { get; set; } = null!;
}
