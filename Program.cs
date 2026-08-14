using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

// Configure services for future EF Core usage. This does not change
// existing behavior; BookingRepository still uses JSON and no DB
// migrations/creation are invoked here.
var services = new ServiceCollection();

// Connection string for local SQLite database
var connectionString = "Data Source=TicketBooking.db";

services.AddDbContext<BookingDbContext>(options =>
    options.UseSqlite(connectionString));

using var serviceProvider = services.BuildServiceProvider();

// Existing application logic remains unchanged and continues to use
// the JSON-based BookingRepository until repository is migrated.
var homeView = new HomeView();
homeView.Run();
