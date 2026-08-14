using Microsoft.EntityFrameworkCore;

public sealed class BookingDbContext : DbContext
{
    public BookingDbContext(DbContextOptions<BookingDbContext> options)
        : base(options)
    {
    }

    public DbSet<BookingEntity> Bookings { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        var booking = modelBuilder.Entity<BookingEntity>();

        // Map to table 'Bookings'
        booking.ToTable("Bookings");

        // Primary key
        booking.HasKey(b => b.Id);

        // Row + SeatNumber is unique (unique constraint to represent a physical seat)
        booking.HasIndex(b => new { b.Row, b.SeatNumber })
               .IsUnique()
               .HasDatabaseName("IX_Bookings_Row_SeatNumber");

        // Configure required fields explicitly
        booking.Property(b => b.CustomerName)
               .IsRequired();

        booking.Property(b => b.Row)
               .IsRequired();

        booking.Property(b => b.SeatNumber)
               .IsRequired();

        booking.Property(b => b.BookingTime)
               .IsRequired();
    }
}
