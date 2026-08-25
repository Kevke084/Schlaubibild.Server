namespace SchlaubiBild.Server.Auth;

/// <summary>
/// Configuration for JWT access token signing and token lifetimes, bound from the "Jwt" config section.
/// </summary>
public class JwtOptions
{
    /// <summary>The <c>iss</c> claim value to embed in issued access tokens, and required on validation.</summary>
    public required string Issuer { get; set; }

    /// <summary>The <c>aud</c> claim value to embed in issued access tokens, and required on validation.</summary>
    public required string Audience { get; set; }

    /// <summary>The symmetric key used to sign and validate access tokens (HMAC-SHA256).</summary>
    public required string Key { get; set; }

    /// <summary>How long an access token remains valid after issuance, in minutes.</summary>
    public int AccessTokenMinutes { get; set; } = 15;

    /// <summary>How long a refresh token remains valid after issuance, in days.</summary>
    public int RefreshTokenDays { get; set; } = 30;
}
