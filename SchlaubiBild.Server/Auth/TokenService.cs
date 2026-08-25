using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SchlaubiBild.Server.Users;

namespace SchlaubiBild.Server.Auth;

/// <inheritdoc cref="ITokenService"/>
/// <remarks>Issues HMAC-signed JWT access tokens and opaque, hashed refresh tokens.</remarks>
public class TokenService(IOptions<JwtOptions> options) : ITokenService
{
    private readonly JwtOptions _options = options.Value;

    /// <inheritdoc cref="ITokenService.CreateAccessToken"/>
    public (string AccessToken, DateTime ExpiresAtUtc) CreateAccessToken(User user)
    {
        var expiresAtUtc = DateTime.UtcNow.AddMinutes(_options.AccessTokenMinutes);

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Name),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _options.Issuer,
            audience: _options.Audience,
            claims: claims,
            expires: expiresAtUtc,
            signingCredentials: credentials);

        return (new JwtSecurityTokenHandler().WriteToken(token), expiresAtUtc);
    }

    /// <inheritdoc cref="ITokenService.CreateRefreshToken"/>
    public (string PlaintextToken, RefreshToken Entity) CreateRefreshToken(Guid userId)
    {
        var plaintextToken = Base64UrlEncoder.Encode(RandomNumberGenerator.GetBytes(64));
        var now = DateTime.UtcNow;

        var entity = new RefreshToken
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            TokenHash = HashToken(plaintextToken),
            CreatedAtUtc = now,
            ExpiresAtUtc = now.AddDays(_options.RefreshTokenDays)
        };

        return (plaintextToken, entity);
    }

    /// <inheritdoc cref="ITokenService.HashToken"/>
    public string HashToken(string plaintextToken)
        => Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(plaintextToken)));
}
