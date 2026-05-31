using cinema_api.dto.request;
using cinema_api.model;

namespace cinema_api.interfaces;

/// <summary>
/// Контракт сервиса сеансов
/// </summary>
public interface ISessionService
{
    /// <summary>
    /// Возвращает список сеансов
    /// </summary>
    Task<IReadOnlyList<Session>> GetAllAsync();

    /// <summary>
    /// Возвращает сеанс по идентификатору
    /// </summary>
    Task<Session?> GetByIdAsync(Guid id);

    /// <summary>
    /// Создаёт сеанс
    /// </summary>
    Task<Session> AddAsync(CreateSessionRequest request);
}