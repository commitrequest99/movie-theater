using Microsoft.EntityFrameworkCore;
using cinema_api.model;

namespace cinema_api.database;

/// <summary>
/// Контекст базы данных кинотеатра
/// </summary>
public class CinemaDbContext(DbContextOptions<CinemaDbContext> options) : DbContext(options)
{
    public DbSet<Movie> Movies { get; set; }
    public DbSet<Session> Sessions { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<Booking> Bookings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Настройки таблицы фильмов
        modelBuilder.Entity<Movie>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Title).HasMaxLength(300).IsRequired();
            entity.Property(x => x.Genre).HasMaxLength(100).IsRequired();
            entity.Property(x => x.TicketPrice).HasPrecision(18, 2);
        });

        // Настройки таблицы сеансов
        modelBuilder.Entity<Session>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.MovieTitle).HasMaxLength(300).IsRequired();
        });

        // Настройки таблицы клиентов
        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.FullName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.Email).HasMaxLength(300).IsRequired();
        });

        // Настройки таблицы бронирований
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.CustomerName).HasMaxLength(200).IsRequired();
            entity.Property(x => x.MovieTitle).HasMaxLength(300).IsRequired();
            entity.Property(x => x.TotalPrice).HasPrecision(18, 2);
        });
    }
}