namespace KinologPlatform.Api.Models;

/// <summary>
/// Картка виводку цуценят, яку створює заводчик.
/// </summary>
public class Litter
{
    public int Id { get; set; }

    public int BreederId { get; set; }

    public Breeder? Breeder { get; set; }

    public LitterStatus Status { get; set; } = LitterStatus.Draft;

    /// <summary>Порода — для реалістичності картки (не обов'язково по ТЗ, але корисно для перевірки).</summary>
    public string Breed { get; set; } = string.Empty;

    public int PuppiesCount { get; set; }

    public DateTime CreatedAt { get; set; }

    /// <summary>Час останньої зміни статусу (наприклад, публікації).</summary>
    public DateTime? UpdatedAt { get; set; }
}
