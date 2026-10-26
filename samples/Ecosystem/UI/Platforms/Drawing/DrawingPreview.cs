using Splat;
namespace Book.Platforms;
public static class DrawingPreview
{
    public static async Task<IBitmap> LoadAsync(IBitmapLoader loader, string filePath)
    {
        await using var stream = File.OpenRead(filePath);
        return await loader.Load(stream, 128, 128) ?? throw new InvalidDataException("The bitmap loader returned no image.");
    }
}

