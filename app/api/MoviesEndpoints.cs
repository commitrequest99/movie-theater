using cinema_api.dto;
using cinema_api.dto.request;
using cinema_api.dto.response;
using cinema_api.interfaces;

namespace cinema_api.api;

public static class MoviesEndpoints
{
    /// <summary>
    /// Группа endpoint-ов для работы с каталогом фильмов
    /// </summary>
    public static RouteGroupBuilder MapMoviesEndpoints(this RouteGroupBuilder api)
    {
        var group = api.MapGroup("/movies").WithTags("Movies");

        group.MapGet("/", async (IMovieService movies, IMapper mapper) =>
            {
                var result = await movies.GetAllAsync();
                return Results.Ok(result.Select(mapper.Map));
            })
            .WithSummary("Получить список фильмов")
            .WithDescription("Возвращает весь репертуар кинотеатра")
            .Produces<IEnumerable<MovieResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{movieId:guid}",
                async (Guid movieId, IMovieService movies, IMapper mapper) =>
            {
                var movie = await movies.GetByIdAsync(movieId);
                return movie is null
                    ? Results.NotFound(new ErrorResponse { Message = "Фильм не найден" })
                    : Results.Ok(mapper.Map(movie));
            })
            .WithSummary("Получить фильм по идентификатору")
            .Produces<MovieResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapPost("/", async (CreateMovieRequest body, IMovieService movies, IMapper mapper) =>
            {
                try
                {
                    var created = await movies.AddAsync(body);
                    return Results.Created($"/api/movies/{created.Id}", mapper.Map(created));
                }
                catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Добавить фильм")
            .Produces<MovieResponse>(StatusCodes.Status201Created)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest);

        group.MapPut("/{movieId:guid}",
                async (Guid movieId, UpdateMovieRequest body, IMovieService movies, IMapper mapper) =>
            {
                try
                {
                    var updated = await movies.UpdateAsync(movieId, body);
                    return updated is null
                        ? Results.NotFound(new ErrorResponse { Message = "Фильм не найден" })
                        : Results.Ok(mapper.Map(updated));
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Изменить фильм")
            .Produces<MovieResponse>(StatusCodes.Status200OK)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        group.MapDelete("/{movieId:guid}",
                async (Guid movieId, IMovieService movies) =>
            {
                try
                {
                    var deleted = await movies.DeleteAsync(movieId);
                    return deleted
                        ? Results.NoContent()
                        : Results.NotFound(new ErrorResponse { Message = "Фильм не найден" });
                }
                catch (InvalidOperationException ex)
                {
                    return Results.BadRequest(new ErrorResponse { Message = ex.Message });
                }
            })
            .WithSummary("Удалить фильм")
            .Produces(StatusCodes.Status204NoContent)
            .Produces<ErrorResponse>(StatusCodes.Status400BadRequest)
            .Produces<ErrorResponse>(StatusCodes.Status404NotFound);

        return api;
    }
}