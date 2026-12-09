public class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public required string Method { get; set; }
    public DateOnly PaymentDate { get; set; }
}