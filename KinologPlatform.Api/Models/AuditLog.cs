namespace KinologPlatform.Api.Models;

/// <summary>
/// Лог дій над сутностями (наприклад, над Litter): успішні публікації
/// та невдалі спроби (вичерпаний ліміт, тощо).
/// </summary>
public class AuditLog
{
    public int Id { get; set; }

    /// <summary>Id сутності, над якою виконувалась дія (наприклад, Litter.Id).</summary>
    public int EntityId { get; set; }

    /// <summary>Опис дії, наприклад "Published for free" або "Publish attempt failed - limits exceeded".</summary>
    public string Action { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}
