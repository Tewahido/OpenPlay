using System;
using System.Collections.Generic;

namespace OpenPlay_API.Domain.Entities;

public partial class MatchField
{
    public Guid MatchFieldId { get; set; }

    public string Name { get; set; } = null!;

    public double Longitude { get; set; }

    public double Latitude { get; set; }

    public string Address { get; set; } = null!;

    public int GameTypeId { get; set; }

    public virtual GameType GameType { get; set; } = null!;

    public virtual ICollection<Game> Games { get; set; } = new List<Game>();
}
