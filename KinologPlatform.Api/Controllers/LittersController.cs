using KinologPlatform.Api.Dtos;
using KinologPlatform.Api.Exceptions;
using KinologPlatform.Api.Models;
using KinologPlatform.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace KinologPlatform.Api.Controllers;

[ApiController]
[Route("api/litters")]
public class LittersController : ControllerBase
{
    private const string BreederIdHeader = "X-Breeder-Id";

    private readonly ILitterService _litterService;

    public LittersController(ILitterService litterService)
    {
        _litterService = litterService;
    }

    /// <summary>
    /// Публікує Litter, якщо його статус Approved і заводчик є власником.
    /// Якщо доступний безкоштовний ліміт - публікує безкоштовно, інакше повертає помилку.
    /// </summary>
    [HttpPost("{litterId:int}/publish")]
    public async Task<ActionResult<PublishResultDto>> Publish(
        int litterId,
        CancellationToken cancellationToken)
    {
        var breederId = GetBreederIdFromHeader();

        var result = await _litterService.PublishAsync(litterId, breederId, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Повертає список виводків поточного заводчика з опціональною фільтрацією
    /// за статусом та базовою пагінацією.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<LitterDto>>> GetLitters(
        [FromQuery] LitterStatus? status,
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var breederId = GetBreederIdFromHeader();

        var result = await _litterService.GetLittersAsync(breederId, status, pageNumber, pageSize, cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// Дістає та валідує заголовок X-Breeder-Id (імітація авторизації поточного користувача).
    /// </summary>
    private int GetBreederIdFromHeader()
    {
        if (!Request.Headers.TryGetValue(BreederIdHeader, out var headerValues) ||
            string.IsNullOrWhiteSpace(headerValues.FirstOrDefault()))
        {
            throw new DomainException($"Заголовок '{BreederIdHeader}' є обов'язковим.");
        }

        if (!int.TryParse(headerValues.First(), out var breederId) || breederId <= 0)
        {
            throw new DomainException($"Заголовок '{BreederIdHeader}' має містити коректний позитивний числовий Id.");
        }

        return breederId;
    }
}
