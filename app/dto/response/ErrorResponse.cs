namespace cinema_api.dto.response;

/// <summary>
/// DTO стандартной ошибки API
/// </summary>
public record ErrorResponse
{
    public string Message { get; init; } = string.Empty;
}