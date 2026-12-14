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


// Gör om imorgon bokning
    public decimal BookRoom(int guestId, int roomNumber, DateTime checkIn, DateTime checkOut)
    {
         if (checkOut <= checkIn)
        {
            throw new ArgumentException("Checkout date must be after checkin date.");
        }

        using var connection = db.CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();

        try
        {
            var existingGuestId = connection.QuerySingleOrDefault<int?>(
                "SELECT id FROM Guest WHERE id = @GuestId",
                new { GuestId = guestId },
                transaction: transaction
            );

            if (existingGuestId == null)
            {
                throw new InvalidOperationException("Guest does not exist.");
            }

              var pricePerNight = connection.QuerySingleOrDefault<decimal?>(
              @"SELECT RoomType.pricePerNight
              FROM Room 
              JOIN RoomType ON RoomType.id = Room.roomTypeId
              WHERE Room.roomNumber = @RoomNumber
              FOR UPDATE",
              new { RoomNumber = roomNumber },
              transaction: transaction);

              if (pricePerNight == null)
              {
                  throw new InvalidOperationException("Room does not exist.");
              }

              var conflictingBooking = connection.QueryFirstOrDefault<int?>(
                @"SELECT 1 
                FROM BookingRoom
                WHERE roomId = @RoomNumber
                AND Cancelled IS NULL
                AND checkInDate < @CheckOutDate
                AND checkOutDate > @CheckInDate
                LIMIT 1
                FOR UPDATE",
                new { RoomNumber = roomNumber, CheckInDate = checkIn, CheckOutDate = checkOut },
                transaction: transaction
              );

              if (conflictingBooking != null)
              {
                  throw new InvalidOperationException("Room is already booked for the selected dates.");
              }

              int nigths = (checkOut - checkIn).Days;
              decimal totalPrice = nigths * pricePerNight.Value;

              connection.Execute(
                @"INSERT INTO Booking (bookingDate, guestId)
                VALUES (@BookingDate, @GuestId)",
                new { BookingDate = DateTime.Today, GuestId = guestId },
                transaction: transaction);

                int bookingId = connection.ExecuteScalar<int>(
                    "SELECT LAST_INSERT_ID()",
                    transaction: transaction
                );

                connection.Execute(
                    @"INSERT INTO BookingRoom (bookingId, roomId, pricePerNight, checkInDate, checkOutDate, fullAmount)
                    VALUES (@BookingId, @RoomId, @PricePerNight, @CheckInDate, @CheckOutDate, @FullAmount)",
                    new { BookingId = bookingId, RoomId = roomNumber, PricePerNight = pricePerNight.Value, CheckInDate = checkIn, CheckOutDate = checkOut, FullAmount = totalPrice },
                    transaction: transaction
                );

                transaction.Commit();
                return totalPrice;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
    
}
