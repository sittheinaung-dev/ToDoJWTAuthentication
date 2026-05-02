using System;
using System.Collections.Generic;

namespace ToDoJWTAuthentication.Database.AppDbContextModels;

public  class RefreshToken
{
    public int RefreshTokenId { get; set; }

    public string TokenHash { get; set; } = null!;

    public string Username { get; set; } = null!;

    public DateTimeOffset ExpiresAtUtc { get; set; }

    public DateTimeOffset CreatedAtUtc { get; set; }

    public DateTimeOffset? RevokedAtUtc { get; set; }

    public string? ReplacedByTokenHash { get; set; }
}
