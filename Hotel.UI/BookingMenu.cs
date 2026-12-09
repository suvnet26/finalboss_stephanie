using Hotel.Infrastructure;

class BookingMenu(BookingRepository bookingRepository) : IMenuOption
{
    public void Run()
    {
        Console.Clear();

        Console.WriteLine("Booking Menu:");
        Console.WriteLine("1: Show All Bookings");
        Console.WriteLine("2: Add Booking");
        Console.WriteLine("3: Cancel Booking");
        Console.WriteLine("4: Check In Guest");
        Console.WriteLine("5: Check Out Guest ");
        Console.WriteLine("6: Back To Main Menu");
        
        Console.Write("Choice: ");
        var input = int.Parse(Console.ReadLine());

        switch (input)
        {
            case 1:
            var bookings = bookingRepository.GetAllAsync().GetAwaiter().GetResult();
            foreach (var booking in bookings)
                Console.WriteLine($"Booking {booking.Id}: {booking.BookingDate}, guest {booking.GuestId}");
            Console.WriteLine("Press Enter to continue...");
            Console.ReadLine();
            break; 
            
            case 2:
            break;

            case 3:
            break;

            case 4:
            break;

            case 5:
            break;

            case 6:
            break;

            default:
            Console.WriteLine("Invalid Option");
            break;
        }
}
     public override string ToString()
    {
        return "[2] Booking Menu";
    }
}