using Dapper;

namespace Hotel.Infrastructure;

public class BookingRepository(SqlDbConnection db)
{
    public IEnumerable<Booking> GetAll()
    {
        const string sql = "SELECT id AS Id, bookingDate AS BookingDate, guestId AS GuestId FROM Booking";

        using var connection = db.CreateConnection();
        return connection.Query<Booking>(sql);
    }

    
}
