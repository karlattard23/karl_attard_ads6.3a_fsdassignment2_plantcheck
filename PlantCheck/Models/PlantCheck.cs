using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PlantCheck.Models;

public class Member
{
    [Key] public string Name { get; set; } = "";
    public string Hash { get; set; } = "";
    public string? Session { get; set; }
}

public record Feedback(string Plant, string Observation, string Advice);

public class PlantResult
{
    public int Id { get; set; }
    public string Owner { get; set; } = "";
    public DateTime CreatedUtc { get; set; } = DateTime.UtcNow;
    public string ImageUrl { get; set; } = "";
    public string PublicId { get; set; } = "";
    public string Plant { get; set; } = "";
    public string Observation { get; set; } = "";
    public string Advice { get; set; } = "";
    [NotMapped] public string Thumbnail => ImageUrl.Replace("/upload/", "/upload/c_fill,w_220,h_194,q_auto/");
    [NotMapped] public string Large => ImageUrl.Replace("/upload/", "/upload/c_limit,w_1100,q_auto/");
}
