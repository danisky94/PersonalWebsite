using Microsoft.AspNetCore.Mvc;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Png;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;

namespace EternalPhoto.Web.Controllers;

[ApiController]
[Route("api/images")]
public class ImagesController(IWebHostEnvironment env, ILogger<ImagesController> logger) : ControllerBase
{
    [HttpGet("{*path}")]
    public async Task<IActionResult> GetImage(
        string path,
        [FromQuery] int? w,
        [FromQuery] int? q,
        [FromQuery] string? format)
    {
        var filePath = Path.Combine(env.WebRootPath, "images", path.Replace('/', Path.DirectorySeparatorChar));
        if (!System.IO.File.Exists(filePath))
            return NotFound();

        // No transform needed — serve directly
        if (!w.HasValue && string.IsNullOrEmpty(format))
        {
            var ext = Path.GetExtension(filePath).TrimStart('.').ToLowerInvariant();
            var mime = ext switch
            {
                "jpg" or "jpeg" => "image/jpeg",
                "png" => "image/png",
                "webp" => "image/webp",
                "gif" => "image/gif",
                _ => "application/octet-stream"
            };
            Response.Headers.CacheControl = "public, max-age=31536000";
            return PhysicalFile(filePath, mime);
        }

        // Determine output format
        var acceptsWebp = Request.Headers.Accept.ToString().Contains("image/webp");
        var outputFormat = format?.ToLowerInvariant() switch
        {
            "webp" => "webp",
            "jpg" or "jpeg" => "jpg",
            "png" => "png",
            _ => acceptsWebp ? "webp" : "jpg"
        };

        // Process image
        try
        {
            using var image = await Image.LoadAsync(filePath);

            if (w.HasValue && w.Value > 0)
            {
                var ratio = (float)image.Height / image.Width;
                var newWidth = Math.Min(w.Value, image.Width);
                var newHeight = (int)(newWidth * ratio);
                image.Mutate(x => x.Resize(newWidth, newHeight));
            }

            var quality = q ?? 85;
            IImageEncoder encoder = outputFormat switch
            {
                "webp" => new WebpEncoder { Quality = quality },
                "png" => new PngEncoder(),
                _ => new JpegEncoder { Quality = quality }
            };

            var contentType = outputFormat switch
            {
                "webp" => "image/webp",
                "png" => "image/png",
                _ => "image/jpeg"
            };

            var ms = new MemoryStream();
            await image.SaveAsync(ms, encoder);
            ms.Position = 0;

            Response.Headers.CacheControl = "public, max-age=31536000";
            var etag = $"\"{filePath.GetHashCode():X8}-{w}-{quality}-{outputFormat}\"";
            Response.Headers.ETag = etag;

            if (Request.Headers.IfNoneMatch == etag)
                return StatusCode(304);

            return File(ms, contentType);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Erro ao processar imagem {Path}", path);
            return StatusCode(500);
        }
    }
}
