namespace KinologPlatform.Api.Exceptions;

/// <summary>
/// Базовий тип для всіх "очікуваних" помилок API, які перехоплює
/// ExceptionHandlingMiddleware і перетворює на стандартизовану JSON-відповідь.
/// </summary>
public abstract class ApiException : Exception
{
    /// <summary>HTTP статус-код, який слід повернути клієнту.</summary>
    public abstract int StatusCode { get; }

    /// <summary>Короткий машинно-читаний код помилки (для клієнтів API).</summary>
    public abstract string ErrorCode { get; }

    protected ApiException(string message) : base(message)
    {
    }
}

/// <summary>
/// Порушення бізнес-правила (наприклад, невірний статус Litter, вичерпаний ліміт,
/// відсутній/некоректний заголовок X-Breeder-Id). Мапиться на HTTP 400.
/// </summary>
public class DomainException : ApiException
{
    public override int StatusCode => StatusCode400;
    public override string ErrorCode => "domain_error";

    private const int StatusCode400 = 400;

    public DomainException(string message) : base(message)
    {
    }
}

/// <summary>
/// Сутність не знайдена. Мапиться на HTTP 404.
/// </summary>
public class NotFoundException : ApiException
{
    public override int StatusCode => 404;
    public override string ErrorCode => "not_found";

    public NotFoundException(string message) : base(message)
    {
    }
}

/// <summary>
/// Спроба виконати дію над чужою сутністю (заводчик намагається
/// опублікувати не свій Litter). Мапиться на HTTP 403.
/// </summary>
public class ForbiddenException : ApiException
{
    public override int StatusCode => 403;
    public override string ErrorCode => "forbidden";

    public ForbiddenException(string message) : base(message)
    {
    }
}
