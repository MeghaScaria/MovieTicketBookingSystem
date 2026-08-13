public sealed class HomeView
{
    private readonly TicketBookingService _bookingService = TicketBookingService.Instance;

    public void Run()
    {
        var isRunning = true;

        while (isRunning)
        {
            ShowMenu();
            Console.Write("Enter your choice: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    BookTicket();
                    break;
                case "2":
                    ShowAvailability();
                    break;
                case "3":
                    CancelTicket();
                    break;
                case "4":
                    isRunning = false;
                    Console.WriteLine("Thank you for using CineComplex.");
                    break;
                default:
                    Console.WriteLine("Invalid menu choice. Please enter a number from 1 to 4.");
                    break;
            }

            Console.WriteLine();
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine("Home - CineComplex Movie Ticket Booking");
        Console.WriteLine(new string('-', 42));
        Console.WriteLine("1. Book Ticket");
        Console.WriteLine("2. Show Availability");
        Console.WriteLine("3. Cancel Ticket");
        Console.WriteLine("4. Exit");
        Console.WriteLine();
    }

    private void BookTicket()
    {
        if (TryReadSeat(out var row, out var seatNumber))
        {
            _bookingService.BookSeat(row, seatNumber, out var message);
            Console.WriteLine(message);
        }
    }

    private void CancelTicket()
    {
        if (TryReadSeat(out var row, out var seatNumber))
        {
            _bookingService.CancelSeat(row, seatNumber, out var message);
            Console.WriteLine(message);
        }
    }

    private void ShowAvailability()
    {
        Console.WriteLine();
        Console.Write("      ");
        for (var seatNumber = 1; seatNumber <= 13; seatNumber++)
        {
            Console.Write($"{seatNumber,3}");
        }

        Console.WriteLine();

        for (var row = 'A'; row <= 'G'; row++)
        {
            Console.Write($"Row {row} ");
            for (var seatNumber = 1; seatNumber <= 13; seatNumber++)
            {
                var symbol = _bookingService.IsSeatBooked(row, seatNumber) ? '-' : 'A';
                Console.Write($"{symbol,3}");
            }

            Console.WriteLine();
        }

        Console.WriteLine();
        Console.WriteLine("A = Available, - = Booked");
    }

    private static bool TryReadSeat(out char row, out int seatNumber)
    {
        row = default;
        seatNumber = default;

        Console.Write("Enter row (A-G): ");
        var rowInput = Console.ReadLine()?.Trim();
        if (string.IsNullOrWhiteSpace(rowInput) || rowInput.Length != 1)
        {
            Console.WriteLine("Invalid row. Please enter a row from A through G.");
            return false;
        }

        row = rowInput[0];

        Console.Write("Enter seat number (1-13): ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out seatNumber))
        {
            Console.WriteLine("Invalid seat number. Please enter a number from 1 through 13.");
            return false;
        }

        return true;
    }
}
