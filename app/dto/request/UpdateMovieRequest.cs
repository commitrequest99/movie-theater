namespace cinema_api.dto.request;

/// <summary>
/// DTO обновления фильма
/// </summary>
public record UpdateMovieRequest
{
    public string Title { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public decimal TicketPrice { get; init; }
}