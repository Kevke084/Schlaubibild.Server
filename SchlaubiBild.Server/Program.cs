using Microsoft.AspNetCore.Mvc;
using SchlaubiBild.Server.Modules;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Bmp;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IModule, ClockModule>();

var app = builder.Build();


app.MapGet("/", async (HttpContext context, IEnumerable<IModule> modules) =>
{
    using var image = new Image<SixLabors.ImageSharp.PixelFormats.Rgb24>(200, 200);

    Rectangle panel = new(0, 0, 100, 40);

    foreach (var module in modules)
    {
        await module.RenderAsync(image, panel, CancellationToken.None);
    }

    context.Response.Headers.ContentType = "image/bmp";
    await image.SaveAsBmpAsync(context.Response.Body, new BmpEncoder()
    {
        BitsPerPixel = BmpBitsPerPixel.Pixel1
    }, CancellationToken.None);
});

app.Run();
