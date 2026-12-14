using Hotel.Infrastructure;
namespace Hotel.Tests;

public class BookingRepositoryTests
{
    [Fact]
    public void CheckOutCantBeBeforeCheckIn()
    {
        // Arrange
        var db = new SqlDbConnection("");
        var repository = new BookingRepository(db);

        DateTime checkIn = new DateTime(2026, 12, 20);
        DateTime checkOut = new DateTime(2026, 12, 19);

        //Act och Assert
        Assert.Throws<ArgumentException>(() =>
        {
            repository.BookRoom(1, 101, checkIn, checkOut);
        });
    }

      [Fact]
    public void CheckoutCantBeTheSameDayAsCheckin()
    {
        // Arrange
        var db = new SqlDbConnection("");
        var repository = new BookingRepository(db);

        DateTime checkIn = new DateTime(2026, 12, 20);
        DateTime checkOut = new DateTime(2026, 12, 20);

        // Act och Assert
        Assert.Throws<ArgumentException>(() =>
        {
            repository.BookRoom(1, 101, checkIn, checkOut);
        });
    }
}
