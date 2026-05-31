namespace cinema_api.dto.response;

/// <summary>
/// DTO ответа с данными клиента
/// </summary>
public record CustomerResponse
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public int BookingsCount { get; init; }
}