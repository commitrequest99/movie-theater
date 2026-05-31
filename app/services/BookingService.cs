using Microsoft.EntityFrameworkCore;
using cinema_api.database;
using cinema_api.dto.request;
using cinema_api.interfaces;
using cinema_api.model;

namespace cinema_api.services;

/// <summary>
/// Сервис создания бронирований и просмотра истории
/// </summary>
public class BookingService(CinemaDbContext db) : IBookingService
{
    public async Task<Booking> CreateAsync(CreateBookingRequest request)
    {
        if (request.SeatsCount <= 0)
        {
            throw new ArgumentException("Количество мест должно быть больше нуля");
        }

        var session = await db.Sessions.FirstOrDefaultAsync(x => x.Id == request.SessionId);
        if (session is null)
        {
            throw new InvalidOperationException("Сеанс не найден");
        }

        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Id == request.CustomerId);
        if (customer is null)
        {
            throw new InvalidOperationException("Клиент не найден");
        }

        if (session.AvailableSeats < request.SeatsCount)
        {
            throw new InvalidOperationException(
                $"Недостаточно свободных мест. Доступно: {session.AvailableSeats}");
        }

        var movie = await db.Movies.FirstOrDefaultAsync(m => m.Id == session.MovieId);
        if (movie is null)
        {
            throw new InvalidOperationException("Фильм для данного сеанса не найден");
        }

        var totalPrice = movie.TicketPrice * request.SeatsCount;

        // Уменьшаем количество доступных мест на сеансе
        session.AvailableSeats -= request.SeatsCount;

        // Увеличиваем счётчик бронирований клиента
        customer.BookingsCount += 1;

        var booking = new Booking
        {
            Id = Guid.NewGuid(),
            CustomerId = customer.Id,
            CustomerName = customer.FullName,
            SessionId = session.Id,
            MovieTitle = session.MovieTitle,
            BookedAtUtc = DateTime.UtcNow,
            SeatsCount = request.SeatsCount,
            TotalPrice = totalPrice
        };

        db.Bookings.Add(booking);
        await db.SaveChangesAsync();

        return booking;
    }

    public async Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(Guid customerId)
        => await db.Bookings
            .AsNoTracking()
            .Where(x => x.CustomerId == customerId)
            .OrderByDescending(x => x.BookedAtUtc)
            .ToListAsync();
}