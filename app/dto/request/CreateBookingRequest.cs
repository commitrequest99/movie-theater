namespace cinema_api.dto.request;

/// <summary>
/// DTO запроса на бронирование мест
/// </summary>
public record CreateBookingRequest
{
    public Guid CustomerId { get; init; }
    public Guid SessionId { get; init; }
    public int SeatsCount { get; init; }
}