using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

// Configure dependency injection and EF Core SQLite DbContext.
var services = new ServiceCollection();

// Connection string for local SQLite database
var connectionString = "Data Source=TicketBooking.db";

services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlite(connectionString));

// Register repository and service with scoped lifetime.
services.AddScoped<BookingRepository>();
services.AddScoped<TicketBookingService>();

// Register HomeView; it will receive TicketBookingService via constructor.
services.AddTransient<HomeView>();

using var serviceProvider = services.BuildServiceProvider();

// Create a scope for the application's services and run the console UI.
using var scope = serviceProvider.CreateScope();

var homeView = scope.ServiceProvider.GetRequiredService<HomeView>();
homeView.Run();
