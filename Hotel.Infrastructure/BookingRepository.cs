using Dapper;

namespace Hotel.Infrastructure;

public class BookingRepository(SqlDbConnection db)
{
    public async Task<IEnumerable<Booking>> GetAllAsync()
    {
        const string sql = "SELECT id AS Id, bookingDate AS BookingDate, guestId AS GuestId FROM Booking";

        await using var connection = db.CreateConnection();
        return await connection.QueryAsync<Booking>(sql);
    }
}
