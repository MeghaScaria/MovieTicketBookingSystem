using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

/// <summary>
/// Design-time factory to create BookingDbContext for EF Core tools (migrations).
/// This keeps design-time configuration out of Program.cs and does not affect runtime wiring.
/// </summary>
public sealed class BookingDbContextFactory : IDesignTimeDbContextFactory<BookingDbContext>
{
    public BookingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<BookingDbContext>();

        // Use the same connection string used at runtime; keep it local to the project.
        optionsBuilder.UseSqlite(DatabaseConfig.ConnectionString);

        return new BookingDbContext(optionsBuilder.Options);
    }
}
