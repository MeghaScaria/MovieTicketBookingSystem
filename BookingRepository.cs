using System.Text.Json;

public sealed class BookingRepository
{
    private readonly string _filePath;

    public BookingRepository()
    {
        _filePath = Path.Combine(
            AppContext.BaseDirectory,
            "bookings.json");
    }

    public List<Seat> Load()
    {
        if (!File.Exists(_filePath))
        {
            return new List<Seat>();
        }

        try
        {
            var json = File.ReadAllText(_filePath);

            if (string.IsNullOrWhiteSpace(json))
            {
                return new List<Seat>();
            }

            return JsonSerializer.Deserialize<List<Seat>>(json)
                   ?? new List<Seat>();
        }
        catch (JsonException)
        {
            return new List<Seat>();
        }
    }

    public void Save(IEnumerable<Seat> seats)
    {
        var options = new JsonSerializerOptions
        {
            WriteIndented = true
        };

        var json = JsonSerializer.Serialize(seats, options);

        File.WriteAllText(_filePath, json);
    }
}