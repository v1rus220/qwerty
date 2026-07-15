namespace KinologPlatform.Api.Services;

/// <summary>
/// Абстракція над відправкою сповіщень (email/push/etc).
/// В реальному проєкті тут був би виклик поштового провайдера чи черги повідомлень.
/// </summary>
public interface INotificationService
{
    Task NotifyLitterPublishedAsync(int litterId, int breederId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Заглушка: імітує відправку email, просто пише повідомлення в консоль/лог.
/// // TODO: замінити на реальну інтеграцію (SendGrid/SMTP) та винести шаблони листів окремо.
/// </summary>
public class NotificationService : INotificationService
{
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(ILogger<NotificationService> logger)
    {
        _logger = logger;
    }

    public Task NotifyLitterPublishedAsync(int litterId, int breederId, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[Email simulation] Litter {LitterId} for breeder {BreederId} has been published. " +
            "An email notification would be sent here.",
            litterId, breederId);

        Console.WriteLine($"[EMAIL] To breeder #{breederId}: Ваш виводок #{litterId} успішно опубліковано!");

        return Task.CompletedTask;
    }
}
