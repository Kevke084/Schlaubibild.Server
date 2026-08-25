using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchlaubiBild.Server.Data;
using SchlaubiBild.Server.Users;

namespace SchlaubiBild.Server.Auth;

/// <summary>
/// Login and refresh-token endpoints for local username/password authentication.
/// </summary>
public static class AuthEndpoints
{
    /// <summary>
    /// Maps <c>POST /auth/login</c> and <c>POST /auth/refresh</c>.
    /// </summary>
    /// <param name="app">The application to map the endpoints onto.</param>
    public static void MapAuthEndpoints(this WebApplication app)
    {
        var group = app.MapGroup("/auth");

        group.MapPost("/login", async (
            LoginRequest request,
            AppDbContext db,
            IPasswordHasher<User> passwordHasher,
            ITokenService tokenService) =>
        {
            var credential = await db.LocalCredentials
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Email == request.Email);

            if (credential is null)
            {
                return Results.Unauthorized();
            }

            var verificationResult = passwordHasher.VerifyHashedPassword(
                credential.User, credential.PasswordHash, request.Password);

            if (verificationResult == PasswordVerificationResult.Failed)
            {
                return Results.Unauthorized();
            }

            if (verificationResult == PasswordVerificationResult.SuccessRehashNeeded)
            {
                credential.PasswordHash = passwordHasher.HashPassword(credential.User, request.Password);
            }

            var (accessToken, expiresAtUtc) = tokenService.CreateAccessToken(credential.User);
            var (plaintextRefreshToken, refreshTokenEntity) = tokenService.CreateRefreshToken(credential.User.Id);

            db.RefreshTokens.Add(refreshTokenEntity);
            await db.SaveChangesAsync();

            return Results.Ok(new TokenResponse(accessToken, plaintextRefreshToken, expiresAtUtc));
        });

        group.MapPost("/refresh", async (
            RefreshRequest request,
            AppDbContext db,
            ITokenService tokenService) =>
        {
            var tokenHash = tokenService.HashToken(request.RefreshToken);

            var existingToken = await db.RefreshTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.TokenHash == tokenHash);

            if (existingToken is null || !existingToken.IsActive)
            {
                return Results.Unauthorized();
            }

            var (accessToken, expiresAtUtc) = tokenService.CreateAccessToken(existingToken.User);
            var (plaintextRefreshToken, newTokenEntity) = tokenService.CreateRefreshToken(existingToken.UserId);

            existingToken.RevokedAtUtc = DateTime.UtcNow;
            existingToken.ReplacedByTokenId = newTokenEntity.Id;
            db.RefreshTokens.Add(newTokenEntity);
            await db.SaveChangesAsync();

            return Results.Ok(new TokenResponse(accessToken, plaintextRefreshToken, expiresAtUtc));
        });
    }
}
