using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlantCheck.Models;
using PlantCheck.Repositories;
using PlantCheck.Services;
using SkiaSharp;

namespace PlantCheck.Controllers;

[Authorize, ApiController]
public class AnalyseController(ICheckRepository checks, IImageRepository images, CodexService codex,
    ILogger<AnalyseController> logger) : ControllerBase
{
    const int Limit = 5 * 1024 * 1024;

    [HttpPost("/api/analyse"), RequestFormLimits(MultipartBodyLengthLimit = Limit)]
    public async Task<IActionResult> Analyse(CancellationToken cancellation)
    {
        if (!Request.HasFormContentType) return BadRequest(new { error = "Send an image as multipart form-data." });
        IFormCollection form;
        try { form = await Request.ReadFormAsync(cancellation); }
        catch (InvalidDataException) { return BadRequest(new { error = "Invalid multipart data or file over 5 MB." }); }
        var image = form.Files["image"];
        if (image == null || image.Length == 0) return BadRequest(new { error = "Choose a photo in the image field." });
        if (form.Files.Count != 1 || image.Length > Limit) return BadRequest(new { error = "Send one photo up to 5 MB." });
        var mime = Path.GetExtension(image.FileName).ToLowerInvariant() switch {
            ".jpg" or ".jpeg" => "image/jpeg", ".png" => "image/png", _ => null
        };
        if (mime == null || mime != image.ContentType)
            return BadRequest(new { error = "Unsupported file. Choose a JPEG or PNG image." });
        try
        {
            using var input = image.OpenReadStream();
            using var codec = SKCodec.Create(input);
            var expected = mime == "image/png" ? SKEncodedImageFormat.Png : SKEncodedImageFormat.Jpeg;
            if (codec == null || codec.EncodedFormat != expected || (long)codec.Info.Width * codec.Info.Height > 16000000)
                return BadRequest(new { error = "Image type mismatch or more than 16 megapixels." });
            using var decoded = new SKBitmap(codec.Info.Width, codec.Info.Height);
            if (codec.GetPixels(decoded.Info, decoded.GetPixels()) != SKCodecResult.Success)
                return BadRequest(new { error = "Incomplete or damaged image." });
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            return BadRequest(new { error = "Cannot read the image. Choose a valid JPEG or PNG." });
        }

        string service = "Codex CLI";
        var result = new PlantResult { Owner = User.Identity!.Name! };
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellation);
            timeout.CancelAfter(TimeSpan.FromMinutes(2));
            var feedback = await codex.Analyse(image, timeout.Token);
            result.Plant = feedback.Plant;
            result.Observation = feedback.Observation;
            result.Advice = feedback.Advice;
            service = "Cloudinary";
            timeout.CancelAfter(TimeSpan.FromSeconds(45));
            (result.ImageUrl, result.PublicId) = await images.Upload(image, timeout.Token);
        }
        catch (Exception ex) when (!cancellation.IsCancellationRequested)
        {
            logger.LogWarning("{Service} failed ({Type})", service, ex.GetType().Name);
            return StatusCode(503, new { error = $"{service} is unavailable. Check its configuration and try again." });
        }
        await checks.Save(result);
        return Ok(new { result.Id, result.Plant, result.Observation, result.Advice, url = $"/results/{result.Id}" });
    }
}
