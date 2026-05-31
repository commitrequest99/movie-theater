using cinema_api.dto;
using cinema_api.dto.request;
using cinema_api.dto.response;
using cinema_api.interfaces;

namespace cinema_api.api;

public static class CustomersEndpoints
{
    /// <summary>
    /// Группа эндпоинтов для работы с клиентами и их историей бронирований
    /// </summary>
    public static RouteGroupBuilder MapCustomersEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/customers").WithTags("Customers");

        group.MapGet("/", async (ICustomerService customers, IMapper mapper) =>
            {
                var result = await customers.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список клиентов")
            .WithDescription("Возвращает всех клиентов и их счётчик бронирований")
            .Produces<IEnumerable<CustomerResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{customerId:guid}",
                async (Guid customerId, ICustomerService customers, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                return customer is null
                    ? Results.NotFound(new ErrorResponse { Message = "Клиент не найден" })
                    : Results.Ok(mapper.Map(customer));
            })
            .WithSummary("Получить клиента по идентификатору")
            .Produces<CustomerResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateCustomerRequest body, ICustomerService customers, IMapper mapper) =>
            {
                try
                {
                    var created = await customers.AddAsync(body);
                    return Results.Created($"/api/customers/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить клиента")
            .Produces<CustomerResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapGet("/{customerId:guid}/bookings",
                async (Guid customerId, ICustomerService customers, IBookingService bookings, IMapper mapper) =>
            {
                var customer = await customers.GetByIdAsync(customerId);
                if (customer is null)
                {
                    return Results.NotFound(new ErrorResponse { Message = "Клиент не найден" });
                }

                var result = await bookings.GetByCustomerIdAsync(customerId);
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить историю бронирований клиента")
            .WithDescription("Возвращает все бронирования конкретного клиента в хронологическом порядке")
            .Produces<IEnumerable<BookingResponse>>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}