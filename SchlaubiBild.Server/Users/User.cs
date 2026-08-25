namespace SchlaubiBild.Server.Users;

/// <summary>
/// An application user account, independent of how it authenticates.
/// </summary>
public class User
{
    /// <summary>The user's unique identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>The user's display name.</summary>
    public required string Name { get; set; }

    /// <summary>The user's local email/password login, if they have one.</summary>
    public LocalCredential? LocalCredential { get; set; }

    /// <summary>The refresh tokens issued to this user, including expired and revoked ones.</summary>
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}
