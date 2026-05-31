using Microsoft.EntityFrameworkCore;
using cinema_api.database;
using cinema_api.dto.request;
using cinema_api.interfaces;
using cinema_api.model;

namespace cinema_api.services;

/// <summary>
/// Сервис доступа к фильмам
/// </summary>
public class MovieService(CinemaDbContext db) : IMovieService
{
    public async Task<IReadOnlyList<Movie>> GetAllAsync()
        => await db.Movies
            .AsNoTracking()
            .OrderBy(x => x.Title)
            .ToListAsync();

    public async Task<Movie?> GetByIdAsync(Guid id)
        => await db.Movies
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Movie> AddAsync(CreateMovieRequest request)
    {
        ValidateMovieFields(request.Title, request.TicketPrice, request.DurationMinutes);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Movies.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Фильм с идентификатором {id} уже существует");
        }

        var entity = new Movie
        {
            Id = id,
            Title = request.Title.Trim(),
            Genre = request.Genre.Trim(),
            DurationMinutes = request.DurationMinutes,
            TicketPrice = request.TicketPrice
        };

        db.Movies.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<Movie?> UpdateAsync(Guid id, UpdateMovieRequest request)
    {
        ValidateMovieFields(request.Title, request.TicketPrice, request.DurationMinutes);

        var entity = await db.Movies.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return null;
        }

        entity.Title = request.Title.Trim();
        entity.Genre = request.Genre.Trim();
        entity.DurationMinutes = request.DurationMinutes;
        entity.TicketPrice = request.TicketPrice;
        await db.SaveChangesAsync();
        return entity;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await db.Movies.FirstOrDefaultAsync(x => x.Id == id);
        if (entity is null)
        {
            return false;
        }

        var usedInSession = await db.Sessions.AnyAsync(s => s.MovieId == id);
        if (usedInSession)
        {
            throw new InvalidOperationException(
                "Нельзя удалить фильм: он указан в одном или нескольких сеансах");
        }

        db.Movies.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }

    private static void ValidateMovieFields(string title, decimal ticketPrice, int durationMinutes)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название фильма не должно быть пустым");
        }

        if (ticketPrice < 0)
        {
            throw new ArgumentException("Цена билета не может быть отрицательной");
        }

        if (durationMinutes <= 0)
        {
            throw new ArgumentException("Продолжительность фильма должна быть больше нуля");
        }
    }
}