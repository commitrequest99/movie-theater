using cinema_api.dto.request;
using cinema_api.model;

namespace cinema_api.interfaces;

/// <summary>
/// Контракт сервиса клиентов
/// </summary>
public interface ICustomerService
{
    /// <summary>
    /// Возвращает список клиентов
    /// </summary>
    Task<IReadOnlyList<Customer>> GetAllAsync();

    /// <summary>
    /// Возвращает клиента по идентификатору
    /// </summary>
    Task<Customer?> GetByIdAsync(Guid id);

    /// <summary>
    /// Создаёт клиента
    /// </summary>
    Task<Customer> AddAsync(CreateCustomerRequest request);
}