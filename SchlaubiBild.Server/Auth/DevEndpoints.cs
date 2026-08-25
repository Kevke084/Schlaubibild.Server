using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SchlaubiBild.Server.Data;
using SchlaubiBild.Server.Users;

namespace SchlaubiBild.Server.Auth;

/// <summary>
/// Request body for <c>POST /dev/seed-user</c>.
/// </summary>
/// <param name="Name">The display name for the new user.</param>
/// <param name="Email">The email address to log in with.</param>
/// <param name="Password">The plaintext password to hash and store.</param>
public record SeedUserRequest(string Name, string Email, string Password);

/// <summary>
/// Development-only endpoints for bootstrapping local test data.
/// </summary>
public static class DevEndpoints
{
    /// <summary>
    /// Maps <c>POST /dev/seed-user</c>, which creates the first local user if none exists yet.
    /// Intended to be mapped only when the host environment is Development.
    /// </summary>
    /// <param name="app">The application to map the endpoint onto.</param>
    public static void MapDevEndpoints(this WebApplication app)
    {
        app.MapPost("/dev/seed-user", async (
            SeedUserRequest request,
            AppDbContext db,
            IPasswordHasher<User> passwordHasher) =>
        {
            if (await db.LocalCredentials.AnyAsync())
            {
                return Results.Conflict("A local user already exists.");
            }

            var user = new User
            {
                Id = Guid.NewGuid(),
                Name = request.Name
            };

            var credential = new LocalCredential
            {
                UserId = user.Id,
                Email = request.Email,
                PasswordHash = string.Empty
            };
            credential.PasswordHash = passwordHasher.HashPassword(user, request.Password);

            user.LocalCredential = credential;

            db.Users.Add(user);
            await db.SaveChangesAsync();

            return Results.Created($"/users/{user.Id}", new { user.Id, user.Name });
        });
    }
}
