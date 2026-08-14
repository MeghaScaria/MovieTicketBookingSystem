using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

// Configure dependency injection and EF Core SQLite DbContext.
var services = new ServiceCollection();

// Configure DbContext using a deterministic connection string from DatabaseConfig
services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlite(DatabaseConfig.ConnectionString));

// Register repository and service with scoped lifetime.
services.AddScoped<BookingRepository>();
services.AddScoped<TicketBookingService>();

// Register HomeView; it will receive TicketBookingService via constructor.
services.AddTransient<HomeView>();

using var serviceProvider = services.BuildServiceProvider();

// Create a scope for the application's services and run the console UI.
using var scope = serviceProvider.CreateScope();

// Ensure database schema is applied using migrations before running the app.
var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
db.Database.Migrate();

var homeView = scope.ServiceProvider.GetRequiredService<HomeView>();
homeView.Run();
