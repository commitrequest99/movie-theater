using cinema_api.dto.response;
using cinema_api.model;

namespace cinema_api.dto;

/// <summary>
/// Реализация маппинга доменных моделей в DTO ответов API
/// </summary>
public class Mapper : IMapper
{
    public MovieResponse Map(Movie movie) => new()
    {
        Id = movie.Id,
        Title = movie.Title,
        Genre = movie.Genre,
        DurationMinutes = movie.DurationMinutes,
        TicketPrice = movie.TicketPrice
    };

    public SessionResponse Map(Session session) => new()
    {
        Id = session.Id,
        MovieId = session.MovieId,
        MovieTitle = session.MovieTitle,
        StartsAtUtc = session.StartsAtUtc,
        TotalSeats = session.TotalSeats,
        AvailableSeats = session.AvailableSeats
    };

    public CustomerResponse Map(Customer customer) => new()
    {
        Id = customer.Id,
        FullName = customer.FullName,
        Email = customer.Email,
        BookingsCount = customer.BookingsCount
    };

    public BookingResponse Map(Booking booking) => new()
    {
        Id = booking.Id,
        CustomerId = booking.CustomerId,
        CustomerName = booking.CustomerName,
        SessionId = booking.SessionId,
        MovieTitle = booking.MovieTitle,
        BookedAtUtc = booking.BookedAtUtc,
        SeatsCount = booking.SeatsCount,
        TotalPrice = booking.TotalPrice
    };
}