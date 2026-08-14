using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public sealed class BookingRepository
{
    private readonly BookingDbContext _context;

    public BookingRepository(BookingDbContext context)
    {
        _context = context ?? throw new ArgumentNullException(nameof(context));
    }

    /// <summary>
    /// Load all bookings from the SQLite database and map to domain Seat objects.
    /// Records are ordered by Row then SeatNumber.
    /// </summary>
    public List<Seat> Load()
    {
        var entities = _context.Bookings
                               .AsNoTracking()
                               .OrderBy(b => b.Row)
                               .ThenBy(b => b.SeatNumber)
                               .ToList();

        var seats = new List<Seat>(entities.Count);

        foreach (var e in entities)
        {
            seats.Add(new Seat(
                e.Row,
                e.SeatNumber,
                e.CustomerName,
                e.CustomerAge,
                e.BookingTime));
        }

        return seats;
    }

    /// <summary>
    /// Replace all BookingEntity records in the database with the provided snapshot of Seat objects.
    /// This method uses a transaction to ensure atomicity.
    /// </summary>
    public void Save(IEnumerable<Seat> seats)
    {
        using var transaction = _context.Database.BeginTransaction();

        try
        {
            // Remove existing records (snapshot replacement strategy)
            _context.Bookings.RemoveRange(_context.Bookings);
            _context.SaveChanges();

            // Map Seat -> BookingEntity
            var entities = seats.Select(s => new BookingEntity
            {
                Row = s.Row,
                SeatNumber = s.SeatNumber,
                CustomerName = s.CustomerName,
                CustomerAge = s.CustomerAge,
                BookingTime = s.BookingTime
            }).ToList();


            if (entities.Count > 0)
            {
                _context.Bookings.AddRange(entities);
                _context.SaveChanges();
            }

            transaction.Commit();
        }
        catch
        {
            // Ensure we rollback on failure and let the error propagate
            try
            {
                transaction.Rollback();
            }
            catch
            {
                // Ignore rollback exceptions; original exception will be rethrown
            }

            throw;
        }
    }
}
