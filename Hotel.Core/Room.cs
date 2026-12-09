public class Room
{
    public int RoomNumber { get; set; }
    public required string Description { get; set; }
    public int RoomTypeId { get; set; }
    public DateOnly AvailableFrom { get; set; }
    public DateOnly? AvailableUntil { get; set; }
}