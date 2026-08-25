namespace SchlaubiBild.Server.Users;

/// <summary>
/// Email/password login credential for a <see cref="User"/>, kept separate from <see cref="User"/> so
/// externally-authenticated users can exist without one.
/// </summary>
public class LocalCredential
{
    /// <summary>The id of the <see cref="User"/> this credential belongs to; also its primary key.</summary>
    public Guid UserId { get; set; }

    /// <summary>The email address used to log in.</summary>
    public required string Email { get; set; }

    /// <summary>The password hash, as produced by <see cref="Microsoft.AspNetCore.Identity.IPasswordHasher{TUser}"/>.</summary>
    public required string PasswordHash { get; set; }

    /// <summary>The user this credential belongs to.</summary>
    public User User { get; set; } = null!;
}
