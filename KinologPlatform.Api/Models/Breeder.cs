namespace KinologPlatform.Api.Models;

/// <summary>
/// Заводчик — власник карток виводків (Litter).
/// Мінімальна сутність, потрібна лише для того, щоб BreederId
/// у Litter/BreederBenefit мав реальний FK, а не "висів у повітрі".
/// </summary>
public class Breeder
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public ICollection<Litter> Litters { get; set; } = new List<Litter>();

    public BreederBenefit? Benefit { get; set; }
}
