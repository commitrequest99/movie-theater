using cinema_api.dto;
using cinema_api.dto.request;
using cinema_api.dto.response;
using cinema_api.interfaces;

namespace cinema_api.api;

public static class BookingsEndpoints
{
    /// <summary>
    /// Группа endpoint-ов для бронирования мест на сеансы
    /// </summary>
    public static RouteGroupBuilder MapBookingsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/bookings").WithTags("Bookings");

        group.MapPost("/", async (CreateBookingRequest body, IBookingService bookings, IMapper mapper) =>
            {
                try
                {
                    var booking = await bookings.CreateAsync(body);
                    return Results.Created($"/api/bookings/{booking.Id}", mapper.Map(booking));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Забронировать места на сеанс")
            .WithDescription("Создаёт бронирование: проверяет свободные места, списывает их с сеанса, увеличивает счётчик бронирований клиента")
            .Produces<BookingResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        return api;
    }
}