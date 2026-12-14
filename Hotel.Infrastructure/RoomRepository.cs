using Dapper;

namespace Hotel.Infrastructure;

public class RoomRepository(SqlDbConnection db)
{
    public IEnumerable<Room> GetAll()
    {
        const string sql = "SELECT roomNumber AS RoomNumber, description as Description, roomTypeId as RoomTypeId, avaliableFrom as AvailableFrom, avaliableUntil as AvailableUntil FROM Room";

        using var connection = db.CreateConnection();
        return connection.Query<Room>(sql);
    }
        public IEnumerable<Room> GetAvailable(DateTime start, DateTime end)
    {
        const string sql = """
        SELECT Room.roomNumber, Room.description
        FROM Room
        WHERE Room.avaliableFrom <= @CheckIn
        AND (Room.avaliableUntil IS NULL OR Room.avaliableUntil >= @CheckOut)
        AND NOT EXISTS (
        SELECT 1
        FROM BookingRoom
        WHERE BookingRoom.roomId = Room.roomNumber
        AND BookingRoom.Cancelled IS NULL
        AND BookingRoom.checkInDate < @CheckOut
        AND BookingRoom.checkOutDate > @CheckIn
        )
        """;

        using var connection = db.CreateConnection();
        return connection.Query<Room>(sql, new { CheckIn = start, CheckOut = end });
    }
}
