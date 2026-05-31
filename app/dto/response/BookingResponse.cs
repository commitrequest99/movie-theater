namespace cinema_api.dto.response;

/// <summary>
/// DTO ответа с данными бронирования
/// </summary>
public record BookingResponse
{
    public Guid Id { get; init; }
    public Guid CustomerId { get; init; }
    public string CustomerName { get; init; } = string.Empty;
    public Guid SessionId { get; init; }
    public string MovieTitle { get; init; } = string.Empty;
    public DateTime BookedAtUtc { get; init; }
    public int SeatsCount { get; init; }
    public decimal TotalPrice { get; init; }
}