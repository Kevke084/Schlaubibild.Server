namespace SchlaubiBild.Server.Users;

/// <summary>
/// A hashed, single-use refresh token issued to a user, with rotation tracked via <see cref="ReplacedByTokenId"/>.
/// </summary>
public class RefreshToken
{
    /// <summary>The token's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>The id of the <see cref="User"/> this token was issued to.</summary>
    public Guid UserId { get; set; }

    /// <summary>The SHA-256 hash (base64-encoded) of the plaintext token; the plaintext itself is never stored.</summary>
    public required string TokenHash { get; set; }

    /// <summary>When this token was issued, in UTC.</summary>
    public DateTime CreatedAtUtc { get; set; }

    /// <summary>When this token stops being usable, in UTC, regardless of revocation.</summary>
    public DateTime ExpiresAtUtc { get; set; }

    /// <summary>When this token was revoked (e.g. by being rotated on refresh), or <see langword="null"/> if it hasn't been.</summary>
    public DateTime? RevokedAtUtc { get; set; }

    /// <summary>The id of the token that replaced this one via rotation, if any.</summary>
    public Guid? ReplacedByTokenId { get; set; }

    /// <summary>The user this token was issued to.</summary>
    public User User { get; set; } = null!;

    /// <summary><see langword="true"/> if this token is neither expired nor revoked, and can still be redeemed.</summary>
    public bool IsActive => RevokedAtUtc is null && ExpiresAtUtc > DateTime.UtcNow;
}
