using System;
using System.Collections.Generic;

namespace OpenPlay_API.Domain.Entities;

public partial class RefreshToken
{
    public Guid RefreshTokenId { get; set; }

    public Guid UserId { get; set; }

    public string Token { get; set; } = null!;

    public DateTimeOffset ExpiryDate { get; set; }

    public virtual User User { get; set; } = null!;
}
