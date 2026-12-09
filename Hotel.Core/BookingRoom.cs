public class BookingRoom
{
    public int BookingId { get; set; }
    public int RoomId { get; set; }
    public decimal PricePerNight { get; set; }
    public DateTime CheckInDate { get; set; }
    public DateTime CheckOutDate { get; set; }
    public DateTime? ActualCheckInDate { get; set; }
    public DateTime? ActualCheckOutDate { get; set; }
    public DateTime? Cancelled { get; set; }
    public decimal FullAmount { get; set; }
}