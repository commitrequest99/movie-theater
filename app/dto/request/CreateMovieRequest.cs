namespace cinema_api.dto.request;

/// <summary>
/// DTO создания фильма
/// </summary>
public record CreateMovieRequest
{
    public Guid? Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public string Genre { get; init; } = string.Empty;
    public int DurationMinutes { get; init; }
    public decimal TicketPrice { get; init; }
}