public sealed class Seat
{
    public Seat(char row, int seatNumber)
    {
        Row = row;
        SeatNumber = seatNumber;
    }

    public char Row { get; }

    public int SeatNumber { get; }

    public override string ToString() => $"{Row}{SeatNumber}";
}
