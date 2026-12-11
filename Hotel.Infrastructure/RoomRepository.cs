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
}
