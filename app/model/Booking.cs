namespace cinema_api.model;

/// <summary>
/// Бронирование мест на сеанс
/// </summary>
public class Booking
{
    /// <summary>
    /// Идентификатор бронирования
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор клиента
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Имя клиента, зафиксированное на момент бронирования
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Идентификатор сеанса
    /// </summary>
    public Guid SessionId { get; set; }

    /// <summary>
    /// Название фильма, зафиксированное на момент бронирования
    /// </summary>
    public string MovieTitle { get; set; } = string.Empty;

    /// <summary>
    /// Время создания бронирования в UTC
    /// </summary>
    public DateTime BookedAtUtc { get; set; }

    /// <summary>
    /// Количество забронированных мест
    /// </summary>
    public int SeatsCount { get; set; }

    /// <summary>
    /// Итоговая стоимость бронирования
    /// </summary>
    public decimal TotalPrice { get; set; }
}