using KinologPlatform.Api.Models;

namespace KinologPlatform.Api.Dtos;

/// <summary>Публічне представлення Litter для відповідей API.</summary>
public class LitterDto
{
    public int Id { get; set; }
    public int BreederId { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Breed { get; set; } = string.Empty;
    public int PuppiesCount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public static LitterDto FromEntity(Litter litter) => new()
    {
        Id = litter.Id,
        BreederId = litter.BreederId,
        Status = litter.Status.ToString(),
        Breed = litter.Breed,
        PuppiesCount = litter.PuppiesCount,
        CreatedAt = litter.CreatedAt,
        UpdatedAt = litter.UpdatedAt
    };
}
