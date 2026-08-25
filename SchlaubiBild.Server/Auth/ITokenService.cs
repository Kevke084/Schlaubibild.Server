using SchlaubiBild.Server.Users;

namespace SchlaubiBild.Server.Auth;

/// <summary>
/// Creates and validates access and refresh tokens for authenticated users.
/// </summary>
public interface ITokenService
{
    /// <summary>
    /// Creates a signed JWT access token for <paramref name="user"/>.
    /// </summary>
    /// <param name="user">The user to issue the token for.</param>
    /// <returns>The encoded access token and its UTC expiry.</returns>
    (string AccessToken, DateTime ExpiresAtUtc) CreateAccessToken(User user);

    /// <summary>
    /// Creates a new refresh token for the given user.
    /// </summary>
    /// <param name="userId">The id of the user to issue the token for.</param>
    /// <returns>
    /// The plaintext token to return to the caller, and the entity (holding only its hash) to persist.
    /// </returns>
    (string PlaintextToken, RefreshToken Entity) CreateRefreshToken(Guid userId);

    /// <summary>
    /// Computes the hash used to store and look up a refresh token, without ever persisting it in plaintext.
    /// </summary>
    /// <param name="plaintextToken">The plaintext token, as returned by <see cref="CreateRefreshToken"/> or presented by a client.</param>
    /// <returns>The token's hash, as stored in <see cref="RefreshToken.TokenHash"/>.</returns>
    string HashToken(string plaintextToken);
}
