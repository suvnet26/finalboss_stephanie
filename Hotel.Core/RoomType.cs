public class RoomType
{
    public int Id { get; set; }
    public required string Name { get; set; }
    public int MaxGuests { get; set; }
    public decimal PricePerNight { get; set; }
}