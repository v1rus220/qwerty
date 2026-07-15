namespace KinologPlatform.Api.Models;

/// <summary>
/// Життєвий цикл картки виводку.
/// Draft -> Submitted -> Approved -> Published.
/// Публікація (POST /publish) дозволена лише зі стану Approved.
/// </summary>
public enum LitterStatus
{
    Draft = 0,
    Submitted = 1,
    Approved = 2,
    Published = 3
}
