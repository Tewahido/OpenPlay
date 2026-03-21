using System;
using System.Collections.Generic;

namespace OpenPlay_API.Domain.Entities;

public partial class GameType
{
    public int GameTypeId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<MatchField> MatchFields { get; set; } = new List<MatchField>();
}
