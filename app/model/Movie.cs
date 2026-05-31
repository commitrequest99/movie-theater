namespace cinema_api.model;

/// <summary>
/// Фильм из репертуара кинотеатра
/// </summary>
public class Movie
{
    /// <summary>
    /// Идентификатор фильма
    /// </summary>
    public Guid Id { get; set; }

    /// <summary>
    /// Название фильма
    /// </summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>
    /// Жанр фильма
    /// </summary>
    public string Genre { get; set; } = string.Empty;

    /// <summary>
    /// Продолжительность в минутах
    /// </summary>
    public int DurationMinutes { get; set; }

    /// <summary>
    /// Цена одного билета
    /// </summary>
    public decimal TicketPrice { get; set; }
}