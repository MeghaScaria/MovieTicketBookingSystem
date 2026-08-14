using System.Linq;
using System.Xml.Serialization;

public sealed class BookingRepository
{
    private readonly string _filePath;

    private static readonly XmlSerializer Serializer =
        new(typeof(List<SeatData>), new XmlRootAttribute("Bookings"));

    public BookingRepository()
    {
        _filePath = Path.Combine(AppContext.BaseDirectory, "bookings.xml");
    }

    public List<Seat> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Seat>();
        }

        try
        {
            using var reader = new StreamReader(_filePath);

            if (reader.Peek() == -1)
            {
                return new List<Seat>();
            }

            var data = (List<SeatData>?)Serializer.Deserialize(reader);

            return data?.Select(ToSeat).ToList() ?? new List<Seat>();
        }
        catch (InvalidOperationException)
        {
            // XmlSerializer wraps malformed-XML errors in InvalidOperationException,
            // not XmlException directly — catch this, not XmlException.
            return new List<Seat>();
        }
        catch (IOException)
        {
            // file locked / disk error mid-read
            return new List<Seat>();
        }
        catch (Exception)
        {
            // Well-formed XML but bad data shape (e.g. empty <Row></Row>) —
            // anything that would blow up ToSeat() rather than the XML parser
            // itself. Same principle as the two catches above: a corrupt file
            // should never crash the app.
            return new List<Seat>();
        }
    }

    public void Save(IEnumerable<Seat> seats)
    {
        try
        {
            var data = seats.Select(ToSeatData).ToList();
            using var writer = new StreamWriter(_filePath);
            Serializer.Serialize(writer, data);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        {
            Console.WriteLine("Warning: could not save bookings to disk. " + ex.Message);
        }
    }

    private static SeatData ToSeatData(Seat seat) => new()
    {
        Row = seat.Row.ToString(),
        SeatNumber = seat.SeatNumber,
        CustomerName = seat.CustomerName,
        CustomerAge = seat.CustomerAge,
        BookingTime = seat.BookingTime
    };

    private static Seat ToSeat(SeatData data) => new(
        data.Row[0],
        data.SeatNumber,
        data.CustomerName,
        data.CustomerAge,
        data.BookingTime);
}