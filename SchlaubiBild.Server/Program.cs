using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Formats.Bmp;
using SixLabors.Fonts;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", async (context) => {
    using var image = new Image<SixLabors.ImageSharp.PixelFormats.Rgb24>(200, 200);

    Rectangle panel = new(0, 0, 20, 20);

    // image.Mutate(ctx => ctx.DrawLine(Pens.Dash(SixLabors.ImageSharp.Color.Magenta, 4), new PointF(20, 20), new PointF(180, 180)));
    // image.Mutate(ctx => ctx.DrawLine(Pens.DashDotDot(SixLabors.ImageSharp.Color.Magenta, 4), new PointF(180, 20), new PointF(20, 180)));
    image.Mutate(ctx => ctx.DrawText("SchlaubiBild", SystemFonts.CreateFont("Arial", 24), SixLabors.ImageSharp.Color.White, new PointF(50, 90)));

    context.Response.Headers.ContentType = "image/bmp";
    await image.SaveAsBmpAsync(context.Response.Body, new BmpEncoder() {
        BitsPerPixel = BmpBitsPerPixel.Pixel1
    }, CancellationToken.None);

});

app.Run();
