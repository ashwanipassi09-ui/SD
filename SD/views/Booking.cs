using SQLite;

namespace SD.Models;

public class Booking
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string PhoneNumber { get; set; } = string.Empty;

    public DateTime WeddingDate { get; set; }

    public int GuestCount { get; set; }

    public string SelectedService { get; set; } = string.Empty;
}