using SixLabors.ImageSharp;

namespace SchlaubiBild.Server.Modules;

/// <summary>
/// A panel that renders itself into a region of the composited dashboard image.
/// </summary>
public interface IModule
{
    /// <summary>
    /// Renders this module's content into <paramref name="rect"/> of <paramref name="image"/>.
    /// </summary>
    /// <param name="image">The dashboard image being composited.</param>
    /// <param name="rect">The region of <paramref name="image"/> this module should draw into.</param>
    /// <param name="cancellationToken">A token to cancel the render.</param>
    Task RenderAsync(Image image, Rectangle rect, CancellationToken cancellationToken);
}