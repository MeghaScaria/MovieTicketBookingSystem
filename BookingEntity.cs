using System;

public sealed class BookingEntity
{
    // Primary key for the database record
    public int Id { get; set; }

    // Row (A-G) represented as a single char
    public char Row { get; set; }

    // Seat number within the row (1-13)
    public int SeatNumber { get; set; }

    // Customer name (non-nullable)
    public string CustomerName { get; set; } = string.Empty;

    // Customer age
    public int CustomerAge { get; set; }

    // When the booking was made
    public DateTime BookingTime { get; set; }
}
