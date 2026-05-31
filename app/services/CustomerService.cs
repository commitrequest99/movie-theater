using Microsoft.EntityFrameworkCore;
using cinema_api.database;
using cinema_api.dto.request;
using cinema_api.interfaces;
using cinema_api.model;

namespace cinema_api.services;

/// <summary>
/// Сервис доступа к клиентам
/// </summary>
public class CustomerService(CinemaDbContext db) : ICustomerService
{
    public async Task<IReadOnlyList<Customer>> GetAllAsync()
        => await db.Customers
            .AsNoTracking()
            .OrderBy(x => x.FullName)
            .ToListAsync();

    public async Task<Customer?> GetByIdAsync(Guid id)
        => await db.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Customer> AddAsync(CreateCustomerRequest request)
    {
        ValidateCustomerFields(request.FullName, request.Email);

        var id = request.Id ?? Guid.NewGuid();
        if (await db.Customers.AnyAsync(x => x.Id == id))
        {
            throw new InvalidOperationException($"Клиент с идентификатором {id} уже существует");
        }

        var entity = new Customer
        {
            Id = id,
            FullName = request.FullName.Trim(),
            Email = request.Email.Trim(),
            BookingsCount = 0
        };

        db.Customers.Add(entity);
        await db.SaveChangesAsync();
        return entity;
    }

    private static void ValidateCustomerFields(string fullName, string email)
    {
        if (string.IsNullOrWhiteSpace(fullName))
        {
            throw new ArgumentException("ФИО клиента не должно быть пустым");
        }

        if (string.IsNullOrWhiteSpace(email))
        {
            throw new ArgumentException("Email не должен быть пустым");
        }
    }
}