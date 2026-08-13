public sealed class Seat
{
    public Seat(
        char row,
        int seatNumber,
        string customerName,
        int customerAge,
        DateTime bookingTime)
    {
        Row = row;
        SeatNumber = seatNumber;
        CustomerName = customerName;
        CustomerAge = customerAge;
        BookingTime = bookingTime;
    }

    public char Row { get; }

    public int SeatNumber { get; }

    public string CustomerName { get; }

    public int CustomerAge { get; }

    public DateTime BookingTime { get; }

    public override string ToString() => $"{Row}{SeatNumber}";
}