// Behöver två sökmetoder föt att hitta gäster en med e-post och en med telefonnummer
using Dapper;
namespace Hotel.Infrastructure;

public class GuestRepository(SqlDbConnection db)
{
    public IEnumerable<Guest> GetAll()
    {
        const string sql = """
        SELECT id as Id, firstName as FirstName, lastName as LastName, email as Email, phoneNumber as PhoneNumber, dateOfBirth as DateOfBirth
        FROM Guest
        """;

        using var connection = db.CreateConnection();
        return connection.Query<Guest>(sql);
    }

    public Guest? SearchByEmail(string email)
    {
        const string sql = """
        SELECT id as Id, firstName as FirstName, lastName as LastName, email as Email, phoneNumber as PhoneNumber, dateOfBirth as DateOfBirth
        FROM Guest
        WHERE email = @Email
        """;

        using var connection = db.CreateConnection();
        return connection.QuerySingleOrDefault<Guest>(sql, new {Email = email});
    } 

    public IEnumerable<Guest> SearchByPhoneNumber (string phoneNumber)
    {
        const string sql = """
        SELECT id as Id, firstName as FirstName, lastName as LastName, email as Email, phoneNumber as PhoneNumber, dateOfBirth as DateOfBirth
        FROM Guest
        WHERE phoneNumber = @PhoneNumber
        """;

        using var connection = db.CreateConnection();
        return connection.Query<Guest>(sql, new {PhoneNumber = phoneNumber});
    }
}