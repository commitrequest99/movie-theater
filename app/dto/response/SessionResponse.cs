namespace cinema_api.dto.response;

/// <summary>
/// DTO ответа с данными сеанса
/// </summary>
public record SessionResponse
{
    public Guid Id { get; init; }
    public Guid MovieId { get; init; }
    public string MovieTitle { get; init; } = string.Empty;
    public DateTime StartsAtUtc { get; init; }
    public int TotalSeats { get; init; }
    public int AvailableSeats { get; init; }
}