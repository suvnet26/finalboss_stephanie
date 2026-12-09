using Dapper;

namespace Hotel.Infrastructure;

public class RoomRepository(SqlDbConnection db)
{
    public async Task<IEnumerable<Room>> GetAllAsync()
    {
        const string sql = "SELECT roomNumber AS RoomNumber, description as Description, roomTypeId as RoomTypeId, avaliableFrom as AvailableFrom, avaliableUntil as AvailableUntil FROM Room";

        await using var connection = db.CreateConnection();
        return await connection.QueryAsync<Room>(sql);
    }
}
