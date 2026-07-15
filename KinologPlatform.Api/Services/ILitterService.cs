using KinologPlatform.Api.Dtos;
using KinologPlatform.Api.Models;

namespace KinologPlatform.Api.Services;

public interface ILitterService
{
    /// <summary>
    /// Публікує Litter для заводчика requestingBreederId, з урахуванням ліміту безкоштовних публікацій.
    /// Кидає DomainException / NotFoundException / ForbiddenException при порушенні правил.
    /// </summary>
    Task<PublishResultDto> PublishAsync(int litterId, int requestingBreederId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Повертає сторінку виводків конкретного заводчика з опціональною фільтрацією за статусом.
    /// </summary>
    Task<PagedResultDto<LitterDto>> GetLittersAsync(
        int breederId,
        LitterStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default);
}
