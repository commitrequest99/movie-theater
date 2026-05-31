using cinema_api.dto;
using cinema_api.dto.request;
using cinema_api.dto.response;
using cinema_api.interfaces;

namespace cinema_api.api;

public static class SessionsEndpoints
{
    /// <summary>
    /// Группа endpoint-ов для работы с сеансами.
    /// </summary>
    public static RouteGroupBuilder MapSessionsEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/sessions").WithTags("Sessions");

        group.MapGet("/", async (ISessionService sessions, IMapper mapper) =>
            {
                var result = await sessions.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список сеансов")
            .WithDescription("Возвращает расписание сеансов с количеством свободных мест.")
            .Produces<IEnumerable<SessionResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{sessionId:guid}",
                async (Guid sessionId, ISessionService sessions, IMapper mapper) =>
            {
                var session = await sessions.GetByIdAsync(sessionId);
                return session is null
                    ? Results.NotFound(new ErrorResponse { Message = "Сеанс не найден." })
                    : Results.Ok(mapper.Map(session));
            })
            .WithSummary("Получить сеанс по идентификатору")
            .Produces<SessionResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateSessionRequest body, ISessionService sessions, IMapper mapper) =>
            {
                try
                {
                    var created = await sessions.AddAsync(body);
                    return Results.Created($"/api/sessions/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Создать сеанс")
            .WithDescription("Создаёт сеанс по идентификатору фильма. Количество свободных мест устанавливается равным TotalSeats.")
            .Produces<SessionResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        return api;
    }
}