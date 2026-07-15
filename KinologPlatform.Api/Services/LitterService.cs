using KinologPlatform.Api.Data;
using KinologPlatform.Api.Dtos;
using KinologPlatform.Api.Exceptions;
using KinologPlatform.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace KinologPlatform.Api.Services;

public class LitterService : ILitterService
{
    private const string ActionPublishedForFree = "Published for free";
    private const string ActionPublishAttemptFailedLimits = "Publish attempt failed - limits exceeded";

    private readonly AppDbContext _db;
    private readonly INotificationService _notificationService;
    private readonly ILogger<LitterService> _logger;

    public LitterService(AppDbContext db, INotificationService notificationService, ILogger<LitterService> logger)
    {
        _db = db;
        _notificationService = notificationService;
        _logger = logger;
    }

    public async Task<PublishResultDto> PublishAsync(int litterId, int requestingBreederId, CancellationToken cancellationToken = default)
    {
        var litter = await _db.Litters.FirstOrDefaultAsync(l => l.Id == litterId, cancellationToken)
            ?? throw new NotFoundException($"Litter з Id={litterId} не знайдено.");

        // Перевірка власника: заводчик може публікувати лише свій Litter.
        if (litter.BreederId != requestingBreederId)
        {
            throw new ForbiddenException("Ви не можете публікувати виводок, який вам не належить.");
        }

        // Перевірка статусу: публікація дозволена лише зі статусу Approved.
        if (litter.Status != LitterStatus.Approved)
        {
            throw new DomainException(
                $"Опублікувати можна лише виводок зі статусом '{LitterStatus.Approved}'. Поточний статус: '{litter.Status}'.");
        }

        var benefit = await _db.BreederBenefits.FirstOrDefaultAsync(b => b.BreederId == requestingBreederId, cancellationToken);

        // Якщо в заводчика взагалі немає запису про бонуси - вважаємо, що безкоштовних публікацій немає.
        var hasFreePublicationAvailable = benefit?.HasFreePublicationAvailable ?? false;

        if (!hasFreePublicationAvailable)
        {
            // Ліміт вичерпано: статус НЕ змінюємо, лише фіксуємо невдалу спробу в лозі.
            _db.AuditLogs.Add(new AuditLog
            {
                EntityId = litter.Id,
                Action = ActionPublishAttemptFailedLimits,
                CreatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync(cancellationToken);

            _logger.LogInformation(
                "Publish attempt failed for litter {LitterId}: free publication limit exceeded for breeder {BreederId}.",
                litter.Id, requestingBreederId);

            throw new DomainException("Ліміт безкоштовних публікацій вичерпано.");
        }

        // Ліміт доступний: інкремент UsedCount, зміна статусу Litter та запис в AuditLog
        // мають виконатись атомарно - в одній транзакції.
        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            benefit!.UsedCount += 1;

            litter.Status = LitterStatus.Published;
            litter.UpdatedAt = DateTime.UtcNow;

            _db.AuditLogs.Add(new AuditLog
            {
                EntityId = litter.Id,
                Action = ActionPublishedForFree,
                CreatedAt = DateTime.UtcNow
            });

            await _db.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        // Побічний ефект (email) навмисно винесений ЗА межі транзакції з БД:
        // якщо надсилання листа "впаде", це не повинно відкочувати вже підтверджену публікацію.
        await _notificationService.NotifyLitterPublishedAsync(litter.Id, litter.BreederId, cancellationToken);

        return new PublishResultDto
        {
            LitterId = litter.Id,
            Status = litter.Status.ToString(),
            PublishedForFree = true,
            RemainingFreePublications = benefit!.FreeLimit - benefit.UsedCount,
            PublishedAt = litter.UpdatedAt!.Value
        };
    }

    public async Task<PagedResultDto<LitterDto>> GetLittersAsync(
        int breederId,
        LitterStatus? status,
        int pageNumber,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        if (pageNumber < 1)
        {
            throw new DomainException("pageNumber має бути більшим або рівним 1.");
        }

        if (pageSize < 1 || pageSize > 100)
        {
            throw new DomainException("pageSize має бути в межах від 1 до 100.");
        }

        var query = _db.Litters.AsNoTracking().Where(l => l.BreederId == breederId);

        if (status.HasValue)
        {
            query = query.Where(l => l.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Матеріалізуємо сутності одним запитом до БД, а в LitterDto мапимо вже
        // в пам'яті - виклик статичного фабричного методу не завжди коректно
        // транслюється провайдером EF Core у SQL-проекцію.
        var litters = await query
            .OrderByDescending(l => l.CreatedAt)
            .ThenByDescending(l => l.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var items = litters.Select(LitterDto.FromEntity).ToList();

        return new PagedResultDto<LitterDto>
        {
            Items = items,
            PageNumber = pageNumber,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }
}
