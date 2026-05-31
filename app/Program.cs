using Microsoft.EntityFrameworkCore;
using cinema_api.api;
using cinema_api.database;
using cinema_api.dto;
using cinema_api.interfaces;
using cinema_api.services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "Cinema API",
        Version = "v1",
        Description = "API кинотеатра: фильмы, сеансы, клиенты, бронирование мест"
    });
});

var connectionString = builder.Configuration.GetConnectionString("Postgres")
    ?? throw new InvalidOperationException("Не найдена строка подключения ConnectionStrings:Postgres");

builder.Services.AddDbContext<CinemaDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

// Сервисы с бизнес-логикой
builder.Services.AddScoped<IMovieService, MovieService>();
builder.Services.AddScoped<ISessionService, SessionService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IBookingService, BookingService>();
builder.Services.AddScoped<IMapper, Mapper>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<CinemaDbContext>();
        await db.Database.EnsureCreatedAsync();
    }

    app.UseSwagger();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/swagger/v1/swagger.json", "Cinema API v1");
        options.RoutePrefix = "swagger";
    });
}

var api = app.MapGroup("/api");
api.MapMoviesEndpoints();
api.MapSessionsEndpoints();
api.MapCustomersEndpoints();
api.MapBookingsEndpoints();

app.MapGet("/", () => Results.Ok(new
{
    message = "Cinema API работает. Откройте /api/movies, /api/sessions, /api/customers"
}));

await app.RunAsync();