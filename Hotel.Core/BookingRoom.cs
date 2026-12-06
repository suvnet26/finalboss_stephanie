public class BookingRoom
{
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public decimal PricePerNight { get; set; }
    public DateOnly CheckInDate { get; set; }
    public DateOnly CheckOutDate { get; set; }
    public int BookedStatusId { get; set; }
}