using cinema_api.dto.response;
using cinema_api.model;

namespace cinema_api.dto;

/// <summary>
/// Контракт маппера доменных моделей в DTO ответов API
/// </summary>
public interface IMapper
{
    /// <summary>
    /// Преобразует фильм в DTO ответа API
    /// </summary>
    MovieResponse Map(Movie movie);

    /// <summary>
    /// Преобразует сеанс в DTO ответа API
    /// </summary>
    SessionResponse Map(Session session);

    /// <summary>
    /// Преобразует клиента в DTO ответа API
    /// </summary>
    CustomerResponse Map(Customer customer);

    /// <summary>
    /// Преобразует бронирование в DTO ответа API
    /// </summary>
    BookingResponse Map(Booking booking);
}