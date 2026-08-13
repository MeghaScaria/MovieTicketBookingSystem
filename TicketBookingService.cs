using DSA;

public sealed class TicketBookingService
{
    private const char FirstRow = 'A';
    private const char LastRow = 'G';
    private const int FirstSeatNumber = 1;
    private const int LastSeatNumber = 13;

    private static readonly Lazy<TicketBookingService> LazyInstance =
        new(() => new TicketBookingService());

    private readonly Dictionary<char, DoublyCircularLinkedList<Seat>> _bookedSeatsByRow;
    private readonly BookingRepository _bookingRepository;

    private TicketBookingService()
    {
        _bookedSeatsByRow =
            new Dictionary<char, DoublyCircularLinkedList<Seat>>();

        for (var row = FirstRow; row <= LastRow; row++)
        {
            _bookedSeatsByRow.Add(
                row,
                new DoublyCircularLinkedList<Seat>());
        }

        _bookingRepository = new BookingRepository();

        LoadBookings();
    }

    public static TicketBookingService Instance => LazyInstance.Value;

    public bool BookSeat(
        char row,
        int seatNumber,
        string customerName,
        int customerAge,
        out string message)
    {
        if (!TryNormalizeSeat(
                row,
                seatNumber,
                out var normalizedRow,
                out message))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            message = "Customer name cannot be empty.";
            return false;
        }

        if (customerAge <= 0 || customerAge > 120)
        {
            message = "Invalid age. Please enter an age between 1 and 120.";
            return false;
        }

        var bookedSeats = _bookedSeatsByRow[normalizedRow];

        var insertIndex = 0;

        var currentNode = bookedSeats.Head;

        while (currentNode is not null &&
               insertIndex < bookedSeats.Count)
        {
            var bookedSeat = currentNode.Data;

            if (bookedSeat.SeatNumber == seatNumber)
            {
                message =
                    $"Seat {normalizedRow}{seatNumber} is already booked.";

                return false;
            }

            if (bookedSeat.SeatNumber > seatNumber)
            {
                break;
            }

            insertIndex++;
            currentNode = currentNode.Next;
        }

        var newSeat = new Seat(
            normalizedRow,
            seatNumber,
            customerName.Trim(),
            customerAge,
            DateTime.Now);

        bookedSeats.InsertInList(
    newSeat,
    insertIndex + 1);

        SaveBookings();

        message =
            $"Seat {normalizedRow}{seatNumber} booked successfully.";

        return true;
    }

    public bool CancelSeat(
        char row,
        int seatNumber,
        out string message)
    {
        if (!TryNormalizeSeat(
                row,
                seatNumber,
                out var normalizedRow,
                out message))
        {
            return false;
        }

        var bookedSeats = _bookedSeatsByRow[normalizedRow];

        var index = 0;

        var currentNode = bookedSeats.Head;

        while (currentNode is not null &&
               index < bookedSeats.Count)
        {
            var bookedSeat = currentNode.Data;

            if (bookedSeat.SeatNumber == seatNumber)
            {
                bookedSeats.DeletListNode(index + 1);

                SaveBookings();

                message =
                    $"Booking for seat {normalizedRow}{seatNumber} cancelled successfully.";

                return true;
            }

            if (bookedSeat.SeatNumber > seatNumber)
            {
                break;
            }

            index++;
            currentNode = currentNode.Next;
        }

        message =
            $"Seat {normalizedRow}{seatNumber} is not currently booked.";

        return false;
    }

    public bool IsSeatBooked(
        char row,
        int seatNumber)
    {
        if (!TryNormalizeSeat(
                row,
                seatNumber,
                out var normalizedRow,
                out _))
        {
            return false;
        }

        var bookedSeats = _bookedSeatsByRow[normalizedRow];

        var currentNode = bookedSeats.Head;

        var visitedCount = 0;

        while (currentNode is not null &&
               visitedCount < bookedSeats.Count)
        {
            var bookedSeat = currentNode.Data;

            if (bookedSeat.SeatNumber == seatNumber)
            {
                return true;
            }

            if (bookedSeat.SeatNumber > seatNumber)
            {
                break;
            }

            visitedCount++;
            currentNode = currentNode.Next;
        }

        return false;
    }

    public bool TryGetSeat(
        char row,
        int seatNumber,
        out Seat? seat,
        out string message)
    {
        seat = null;

        if (!TryNormalizeSeat(
                row,
                seatNumber,
                out var normalizedRow,
                out message))
        {
            return false;
        }

        var bookedSeats = _bookedSeatsByRow[normalizedRow];

        var currentNode = bookedSeats.Head;

        var visitedCount = 0;

        while (currentNode is not null &&
               visitedCount < bookedSeats.Count)
        {
            var bookedSeat = currentNode.Data;

            if (bookedSeat.SeatNumber == seatNumber)
            {
                seat = bookedSeat;

                message =
                    $"Seat {normalizedRow}{seatNumber} is booked.";

                return true;
            }

            if (bookedSeat.SeatNumber > seatNumber)
            {
                break;
            }

            visitedCount++;
            currentNode = currentNode.Next;
        }

        message =
            $"Seat {normalizedRow}{seatNumber} is currently available.";

        return false;
    }

    public bool UpdateBookingDetails(
    char row,
    int seatNumber,
    string customerName,
    int customerAge,
    out string message)
    {
        if (!TryNormalizeSeat(
                row,
                seatNumber,
                out var normalizedRow,
                out message))
        {
            return false;
        }

        if (string.IsNullOrWhiteSpace(customerName))
        {
            message = "Customer name cannot be empty.";
            return false;
        }

        if (customerAge < 1 || customerAge > 120)
        {
            message = "Invalid age. Please enter an age between 1 and 120.";
            return false;
        }

        var bookedSeats = _bookedSeatsByRow[normalizedRow];

        var currentNode = bookedSeats.Head;
        var position = 1;
        var visitedCount = 0;

        while (currentNode is not null &&
               visitedCount < bookedSeats.Count)
        {
            var bookedSeat = currentNode.Data;

            if (bookedSeat.SeatNumber == seatNumber)
            {
                var updatedSeat = new Seat(
                    normalizedRow,
                    seatNumber,
                    customerName.Trim(),
                    customerAge,
                    bookedSeat.BookingTime);

                var updated = bookedSeats.UpdateNode(
                updatedSeat,
                position);

                if (!updated)
                {
                    message = "Unable to update the booking.";
                    return false;
                }

                SaveBookings();

                message =
                    $"Booking details for seat {normalizedRow}{seatNumber} updated successfully.";

                return true;
            }

            if (bookedSeat.SeatNumber > seatNumber)
            {
                break;
            }

            currentNode = currentNode.Next;
            position++;
            visitedCount++;
        }

        message =
            $"Seat {normalizedRow}{seatNumber} is not currently booked.";

        return false;
    }

    private static bool TryNormalizeSeat(
        char row,
        int seatNumber,
        out char normalizedRow,
        out string message)
    {
        normalizedRow = char.ToUpperInvariant(row);

        if (normalizedRow < FirstRow ||
            normalizedRow > LastRow)
        {
            message =
                "Invalid row. Please enter a row from A through G.";

            return false;
        }

        if (seatNumber < FirstSeatNumber ||
            seatNumber > LastSeatNumber)
        {
            message =
                "Invalid seat number. Please enter a number from 1 through 13.";

            return false;
        }

        message = string.Empty;

        return true;
    }

    private void LoadBookings()
    {
        var savedSeats = _bookingRepository.Load();

        foreach (var seat in savedSeats)
        {
            var bookedSeats = _bookedSeatsByRow[seat.Row];

            var insertIndex = 0;

            var currentNode = bookedSeats.Head;

            while (currentNode is not null &&
                   insertIndex < bookedSeats.Count)
            {
                if (currentNode.Data.SeatNumber > seat.SeatNumber)
                {
                    break;
                }

                insertIndex++;

                currentNode = currentNode.Next;
            }

            bookedSeats.InsertInList(
                seat,
                insertIndex + 1);
        }
    }
    private void SaveBookings()
    {
        var allSeats = new List<Seat>();

        for (var row = FirstRow;
             row <= LastRow;
             row++)
        {
            var bookedSeats = _bookedSeatsByRow[row];

            foreach (var seat in bookedSeats)
            {
                allSeats.Add(seat);
            }
        }

        _bookingRepository.Save(allSeats);
    }
}
