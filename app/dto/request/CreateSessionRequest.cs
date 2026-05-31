namespace cinema_api.dto.request;

/// <summary>
/// DTO создания сеанса
/// </summary>
public record CreateSessionRequest
{
    public Guid? Id { get; init; }
    public Guid MovieId { get; init; }
    public DateTime StartsAtUtc { get; init; }
    public int TotalSeats { get; init; }
}