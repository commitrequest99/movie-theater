namespace cinema_api.dto.response;

/// <summary>
/// DTO ответа с данными фильма
/// </summary>
public record MovieResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public decimal TicketPrice { get; init; }
}