namespace cinema_api.model;

/// <summary>
/// Сеанс: показ конкретного фильма в определённое время
/// </summary>
public class Session
{
    /// <summary>
    /// Идентификатор сеанса
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Идентификатор фильма
    /// </summary>
    public Guid MovieId { get; set; }

    /// <summary>
    /// Название фильма, зафиксированное при создании сеанса
    /// </summary>
    public string MovieTitle { get; set; } = string.Empty;

    /// <summary>
    /// Дата и время начала сеанса в UTC
    /// </summary>
    public DateTime StartsAtUtc { get; set; }

    /// <summary>
    /// Общее количество мест в зале
    /// </summary>
    public int TotalSeats { get; set; }

    /// <summary>
    /// Количество свободных мест
    /// </summary>
    public int AvailableSeats { get; set; }
}