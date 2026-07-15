namespace KinologPlatform.Api.Models;

/// <summary>
/// Бонусний ліміт заводчика на безкоштовні публікації.
/// Один запис на одного заводчика (BreederId є унікальним і одночасно PK).
/// </summary>
public class BreederBenefit
{
    /// <summary>PK одночасно є FK на Breeder — one-to-one зв'язок.</summary>
    public int BreederId { get; set; }

    public Breeder? Breeder { get; set; }

    /// <summary>Загальний ліміт безкоштовних публікацій.</summary>
    public int FreeLimit { get; set; }

    /// <summary>Скільки безкоштовних публікацій вже використано.</summary>
    public int UsedCount { get; set; }

    public bool HasFreePublicationAvailable => UsedCount < FreeLimit;
}
