namespace SchlaubiBild.Server.Auth;

/// <summary>
/// Request body for <c>POST /auth/login</c>.
/// </summary>
/// <param name="Email">The local credential's email address.</param>
/// <param name="Password">The account's plaintext password.</param>
public record LoginRequest(string Email, string Password);

/// <summary>
/// Request body for <c>POST /auth/refresh</c>.
/// </summary>
/// <param name="RefreshToken">The plaintext refresh token previously issued to the client.</param>
public record RefreshRequest(string RefreshToken);

/// <summary>
/// A freshly issued access/refresh token pair returned from login or refresh.
/// </summary>
/// <param name="AccessToken">The signed JWT access token.</param>
/// <param name="RefreshToken">The plaintext refresh token; store it and present it to <c>/auth/refresh</c> to obtain a new pair.</param>
/// <param name="AccessTokenExpiresAtUtc">The UTC instant at which <paramref name="AccessToken"/> expires.</param>
public record TokenResponse(string AccessToken, string RefreshToken, DateTime AccessTokenExpiresAtUtc);
