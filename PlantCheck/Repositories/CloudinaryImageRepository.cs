using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace PlantCheck.Repositories;
public interface IImageRepository
{
    Task<(string Url, string PublicId)> Upload(IFormFile image, CancellationToken token);
}
public class CloudinaryImageRepository(IConfiguration config) : IImageRepository
{
    public async Task<(string Url, string PublicId)> Upload(IFormFile image, CancellationToken token)
    {
        var settings = config.GetSection("Cloudinary");
        if (new[] { "CloudName", "ApiKey", "ApiSecret" }.Any(k => string.IsNullOrWhiteSpace(settings[k])))
            throw new InvalidOperationException("Missing Cloudinary configuration.");
        var cloud = new Cloudinary(new Account(settings["CloudName"], settings["ApiKey"], settings["ApiSecret"]));
        using var stream = image.OpenReadStream();
        var result = await cloud.UploadAsync(new ImageUploadParams {
            File = new FileDescription("leaf" + Path.GetExtension(image.FileName), stream),
            PublicId = "plantcheck/" + Guid.NewGuid().ToString("N"), Overwrite = false
        }, token);
        if (result.Error != null || result.SecureUrl == null || string.IsNullOrEmpty(result.PublicId))
            throw new InvalidOperationException("Upload failed.");
        return (result.SecureUrl.ToString(), result.PublicId);
    }
}
