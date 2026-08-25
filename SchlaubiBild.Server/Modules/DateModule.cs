using System.Globalization;
using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.Processing;

namespace SchlaubiBild.Server.Modules;

public class DateModule : IModule
{
    private static readonly Font Font = SystemFonts.CreateFont("Arial", 24);

    public Task RenderAsync(Image image, Rectangle rect, CancellationToken cancellationToken)
    {
        var nowText = DateTime.Now.ToString("ddd dd-MM-yy", CultureInfo.CreateSpecificCulture("de-DE"));
        //DateTime.Now.ToString("HH:mm:ss", CultureInfo.CreateSpecificCulture("de-DE"));

        image.Mutate(ctx =>
        {
            // Draw a border
            ctx.Draw(Pens.Solid(Color.White, 5), rect);

            // Draw the date text
            ctx.DrawText(nowText, Font, Color.White, new PointF(rect.X + 10, rect.Y + 10));
        });

        return Task.CompletedTask;
    }
}