using SixLabors.ImageSharp;

namespace SchlaubiBild.Server.Modules;

public interface IModule
{
    Task RenderAsync(Image image, Rectangle rect, CancellationToken cancellationToken);
}