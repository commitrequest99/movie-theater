using cinema_api.dto.request;
using cinema_api.model;

namespace cinema_api.interfaces;

/// <summary>
/// Контракт сервиса бронирований
/// </summary>
public interface IBookingService
{
    /// <summary>
    /// Создаёт бронирование: проверяет клиента, сеанс, свободные места,
    /// уменьшает доступные места, увеличивает счётчик бронирований клиента
    /// Бросает исключение, если входные данные невалидны
    /// </summary>
    Task<Booking> CreateAsync(CreateBookingRequest request);

    /// <summary>
    /// Возвращает список бронирований клиента
    /// </summary>
    Task<IReadOnlyList<Booking>> GetByCustomerIdAsync(Guid customerId);
}