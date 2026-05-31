using Microsoft.EntityFrameworkCore;
using cinema_api.database;
using cinema_api.dto.request;
using cinema_api.interfaces;
using cinema_api.model;

namespace cinema_api.services;

/// <summary>
/// Сервис доступа к сеансам
/// </summary>
public class SessionService(CinemaDbContext db) : ISessionService
{
    public async Task<IReadOnlyList<Session>> GetAllAsync()
        => await db.Sessions
            .AsNoTracking()
            .OrderBy(x => x.StartsAtUtc)
            .ToListAsync();

    public async Task<Session?> GetByIdAsync(Guid id)
        => await db.Sessions
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Session> AddAsync(CreateSessionRequest request)
    {
        if (request.TotalSeats <= 0)
        {
            throw new ArgumentException("Количество мест должно быть больше нуля");
        }

        var movie = await db.Movies.FirstOrDefaultAsync(m => m.Id == request.MovieId);
        if (movie is null)
        {
            throw new InvalidOperationException("Фильм с указанным MovieId не найден");
        }

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Sessions.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Сеанс с идентификатором {id} уже существует");
        }

        var entity = new Session
        {
            Id = id,
            MovieId = movie.Id,
            MovieTitle = movie.Title,
            StartsAtUtc = request.StartsAtUtc,
            TotalSeats = request.TotalSeats,
            AvailableSeats = request.TotalSeats
        };

        db.Sessions.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }
}