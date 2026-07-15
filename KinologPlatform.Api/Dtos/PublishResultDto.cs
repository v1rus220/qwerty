namespace KinologPlatform.Api.Dtos;

/// <summary>Результат успішної публікації виводку.</summary>
public class PublishResultDto
{
    public int LitterId { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool PublishedForFree { get; set; }
    public int RemainingFreePublications { get; set; }
    public DateTime PublishedAt { get; set; }
}
