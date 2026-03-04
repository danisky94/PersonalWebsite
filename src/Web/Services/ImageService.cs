using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Processing;

namespace EternalPhoto.Web.Services;

public class ImageService(IWebHostEnvironment env)
{
    private readonly string _imagesRoot = Path.Combine(env.WebRootPath, "images");

    public async Task<string> SalvarFotoAsync(IFormFile file, string pasta)
    {
        var dir = Path.Combine(_imagesRoot, pasta);
        Directory.CreateDirectory(dir);

        var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
        var fileName = $"{Guid.NewGuid()}{ext}";
        var fullPath = Path.Combine(dir, fileName);

        await using var stream = file.OpenReadStream();
        using var image = await Image.LoadAsync(stream);

        // Save original
        await image.SaveAsync(fullPath);

        return $"images/{pasta}/{fileName}";
    }

    public void EliminarFoto(string caminhoRelativo)
    {
        var fullPath = Path.Combine(env.WebRootPath, caminhoRelativo.TrimStart('/'));
        if (File.Exists(fullPath))
            File.Delete(fullPath);
    }

    public async Task<(int Largura, int Altura)> GetDimensoesAsync(string caminhoRelativo)
    {
        var fullPath = Path.Combine(env.WebRootPath, caminhoRelativo.TrimStart('/'));
        if (!File.Exists(fullPath)) return (0, 0);

        using var image = await Image.LoadAsync(fullPath);
        return (image.Width, image.Height);
    }
}
