using cinema_api.dto.request;
using cinema_api.model;

namespace cinema_api.interfaces;

/// <summary>
/// Контракт сервиса каталога фильмов
/// </summary>
public interface IMovieService
{
    /// <summary>
    /// Возвращает все фильмы
    /// </summary>
    Task<IReadOnlyList<Movie>> GetAllAsync();

    /// <summary>
    /// Возвращает фильм по идентификатору
    /// </summary>
    Task<Movie?> GetByIdAsync(Guid id);

    /// <summary>
    /// Создаёт фильм
    /// </summary>
    Task<Movie> AddAsync(CreateMovieRequest request);

    /// <summary>
    /// Обновляет фильм
    /// </summary>
    Task<Movie?> UpdateAsync(Guid id, UpdateMovieRequest request);

    /// <summary>
    /// Удаляет фильм
    /// </summary>
    Task<bool> DeleteAsync(Guid id);
}