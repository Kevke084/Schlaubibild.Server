using System.Security.Claims;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using SchlaubiBild.Server.Auth;
using SchlaubiBild.Server.Data;
using SchlaubiBild.Server.Modules;
using SchlaubiBild.Server.Users;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Bmp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IModule, ClockModule>();
builder.Services.AddSingleton<IModule, DateModule>();
builder.Services.AddSingleton<IModule, CalendarModule>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.Migrate();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapAuthEndpoints();

app.MapGet("/me", (ClaimsPrincipal user) => Results.Ok(new
{
    Id = user.FindFirstValue(ClaimTypes.NameIdentifier),
    Name = user.FindFirstValue(ClaimTypes.Name)
})).RequireAuthorization("AuthenticatedUser");

if (app.Environment.IsDevelopment())
{
    app.MapDevEndpoints();
}

app.MapGet("/", async (HttpContext context, IEnumerable<IModule> modules) =>
{
    using var image = new Image<SixLabors.ImageSharp.PixelFormats.Rgb24>(1000, 2000);

    Rectangle panel = new(0, 0, 400, 400);

    foreach (var module in modules)
    {
        await module.RenderAsync(image, panel, CancellationToken.None); // Übergabe - Interface IModule
        panel.Offset(00,40);
    }

    context.Response.Headers.ContentType = "image/bmp";
    await image.SaveAsBmpAsync(context.Response.Body, new BmpEncoder()
    {
        BitsPerPixel = BmpBitsPerPixel.Pixel1
    }, CancellationToken.None);
});

app.Run();
