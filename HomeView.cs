public sealed class HomeView
{
    private readonly TicketBookingService _bookingService;

    public HomeView(TicketBookingService bookingService)
    {
        _bookingService = bookingService ?? throw new ArgumentNullException(nameof(bookingService));
    }

    public void Run()
    {
        var isRunning = true;

        while (isRunning)
        {
            Console.Clear();

            ShowMenu();

            Console.Write("Enter your choice: ");

            switch (Console.ReadLine()?.Trim())
            {
                case "1":
                    Console.Clear();
                    BookTicket();
                    Pause();
                    break;

                case "2":
                    Console.Clear();
                    ShowAvailability();
                    Pause();
                    break;

                case "3":
                    Console.Clear();
                    CancelTicket();
                    Pause();
                    break;

                case "4":
                    Console.Clear();
                    ViewSeatDetails();
                    Pause();
                    break;

                case "5":
                    Console.Clear();
                    UpdateBookingDetails();
                    Pause();
                    break;

                case "6":
                    Console.Clear();
                    isRunning = false;

                    Console.WriteLine(
                        "Thank you for using CineComplex.");

                    break;

                default:
                    Console.Clear();

                    Console.WriteLine(
                        "Invalid menu choice. Please enter a number from 1 to 6.");

                    Pause();
                    break;
            }
        }
    }

    private static void ShowMenu()
    {
        Console.WriteLine(
            "Home - CineComplex Movie Ticket Booking");

        Console.WriteLine(
            new string('-', 42));

        Console.WriteLine("1. Book Ticket");
        Console.WriteLine("2. Show Availability");
        Console.WriteLine("3. Cancel Ticket");
        Console.WriteLine("4. View Seat Details");
        Console.WriteLine("5. Update Booking Details");
        Console.WriteLine("6. Exit");

        Console.WriteLine();
    }

    private void BookTicket()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("               BOOK TICKET");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        string customerName;

        // Keep asking until a valid name is entered.
        while (true)
        {
            Console.Write("Enter customer name: ");
            customerName = Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(customerName))
            {
                break;
            }

            Console.WriteLine("Invalid name. Please enter a valid name.");
            Console.WriteLine();
        }

        int customerAge;

        // Keep asking until a valid age is entered.
        while (true)
        {
            Console.Write("Enter customer age: ");

            if (int.TryParse(Console.ReadLine()?.Trim(), out customerAge) &&
                customerAge >= 1 &&
                customerAge <= 120)
            {
                break;
            }

            Console.WriteLine(
                "Invalid age. Please enter an age between 1 and 120.");

            Console.WriteLine();
        }

        // Keep asking for a seat until the booking succeeds.
        while (true)
        {
            if (!TryReadSeat(out var row, out var seatNumber))
            {
                Console.WriteLine();
                continue;
            }

            if (_bookingService.BookSeat(
                    row,
                    seatNumber,
                    customerName,
                    customerAge,
                    out var message))
            {
                Console.WriteLine();
                Console.WriteLine(message);
                break;
            }

            Console.WriteLine();
            Console.WriteLine(message);
            Console.WriteLine("Please enter a different seat.");
            Console.WriteLine();
        }
    }

    private void CancelTicket()
    {
        if (TryReadSeat(
                out var row,
                out var seatNumber))
        {
            _bookingService.CancelSeat(
                row,
                seatNumber,
                out var message);

            Console.WriteLine(message);
        }
    }

    private void ViewSeatDetails()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("           VIEW SEAT DETAILS");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        Console.WriteLine("              AVAILABILITY");
        Console.WriteLine();

        ShowAvailability();

        Console.WriteLine();
        Console.WriteLine("------------------------------------------");

        if (!TryReadSeat(out var row, out var seatNumber))
        {
            return;
        }

        if (_bookingService.TryGetSeat(
                row,
                seatNumber,
                out var seat,
                out var message))
        {
            Console.WriteLine();
            Console.WriteLine("------------------------------------------");
            Console.WriteLine("             SEAT DETAILS");
            Console.WriteLine("------------------------------------------");

            Console.WriteLine(
                $"Seat           : {seat!.Row}{seat.SeatNumber}");

            Console.WriteLine(
                "Status         : Booked");

            Console.WriteLine(
                $"Customer Name  : {seat.CustomerName}");

            Console.WriteLine(
                $"Customer Age   : {seat.CustomerAge}");

            Console.WriteLine(
                $"Booking Time   : {seat.BookingTime:dd-MMM-yyyy hh:mm tt}");

            Console.WriteLine("------------------------------------------");
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine(message);
        }
    }

    private void ShowAvailability()
    {
        Console.WriteLine();

        Console.Write("      ");

        for (var seatNumber = 1;
             seatNumber <= 13;
             seatNumber++)
        {
            Console.Write($"{seatNumber,3}");
        }

        Console.WriteLine();

        for (var row = 'A';
             row <= 'G';
             row++)
        {
            Console.Write($"Row {row} ");

            for (var seatNumber = 1;
                 seatNumber <= 13;
                 seatNumber++)
            {
                var symbol =
                    _bookingService.IsSeatBooked(
                        row,
                        seatNumber)
                        ? '-'
                        : 'A';

                Console.Write($"{symbol,3}");
            }

            Console.WriteLine();
        }

        Console.WriteLine();

        Console.WriteLine(
            "A = Available, - = Booked");
    }

    private static bool TryReadSeat(
    out char row,
    out int seatNumber)
    {
        row = default;
        seatNumber = default;

        Console.Write("Enter row (A-G): ");

        var rowInput = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(rowInput) ||
            rowInput.Length != 1)
        {
            Console.WriteLine(
                "Invalid row. Please enter a single letter from A through G.");

            return false;
        }

        row = char.ToUpperInvariant(rowInput[0]);

        if (row < 'A' || row > 'G')
        {
            Console.WriteLine(
                "Invalid row. Please enter a row from A through G.");

            return false;
        }

        Console.Write("Enter seat number (1-13): ");

        if (!int.TryParse(
                Console.ReadLine()?.Trim(),
                out seatNumber))
        {
            Console.WriteLine(
                "Invalid seat number. Please enter a number from 1 through 13.");

            return false;
        }

        if (seatNumber < 1 || seatNumber > 13)
        {
            Console.WriteLine(
                "Invalid seat number. Please enter a number from 1 through 13.");

            return false;
        }

        return true;
    }
    private void UpdateBookingDetails()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine("          UPDATE BOOKING DETAILS");
        Console.WriteLine("==========================================");
        Console.WriteLine();

        Console.WriteLine("              AVAILABILITY");
        Console.WriteLine();

        ShowAvailability();

        Console.WriteLine();
        Console.WriteLine("------------------------------------------");

        if (!TryReadSeat(out var row, out var seatNumber))
        {
            return;
        }

        if (!_bookingService.TryGetSeat(
                row,
                seatNumber,
                out var existingSeat,
                out var message))
        {
            Console.WriteLine();
            Console.WriteLine(message);
            return;
        }

        Console.WriteLine();
        Console.WriteLine("Current Booking Details");
        Console.WriteLine("------------------------------------------");

        Console.WriteLine(
            $"Customer Name  : {existingSeat!.CustomerName}");

        Console.WriteLine(
            $"Customer Age   : {existingSeat.CustomerAge}");

        Console.WriteLine(
            $"Booking Time   : {existingSeat.BookingTime:dd-MMM-yyyy hh:mm tt}");

        Console.WriteLine("------------------------------------------");
        Console.WriteLine();

        string customerName;

        while (true)
        {
            Console.Write(
                "Enter new customer name: ");

            customerName =
                Console.ReadLine()?.Trim() ?? "";

            if (!string.IsNullOrWhiteSpace(customerName))
            {
                break;
            }

            Console.WriteLine(
                "Invalid name. Please enter a valid name.");

            Console.WriteLine();
        }

        int customerAge;

        while (true)
        {
            Console.Write(
                "Enter new customer age: ");

            if (int.TryParse(
                    Console.ReadLine()?.Trim(),
                    out customerAge) &&
                customerAge >= 1 &&
                customerAge <= 120)
            {
                break;
            }

            Console.WriteLine(
                "Invalid age. Please enter an age between 1 and 120.");

            Console.WriteLine();
        }

        if (_bookingService.UpdateBookingDetails(
                row,
                seatNumber,
                customerName,
                customerAge,
                out message))
        {
            Console.WriteLine();
            Console.WriteLine(message);
        }
        else
        {
            Console.WriteLine();
            Console.WriteLine(message);
        }
    }
    private static void Pause()
    {
        Console.WriteLine();
        Console.WriteLine("Press Enter to return to the main menu...");
        Console.ReadLine();
    }
}