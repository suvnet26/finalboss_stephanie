using System.Globalization;
using Hotel.Infrastructure;

class BookingMenu(BookingRepository bookingRepository, GuestRepository guestRepository, RoomRepository roomRepository) : IMenuOption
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
                var bookings = bookingRepository.GetAll();
                foreach (var booking in bookings)
                    Console.WriteLine($"Booking {booking.Id}: {booking.BookingDate}, guest {booking.GuestId}");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                break;

            case 2:
                {
                    var guests = new List<Guest>();

                    Console.WriteLine("1: Search by email");
                    Console.WriteLine("2: Search by phone number");
                    string? choice = Console.ReadLine();

                    Console.Write("Search value: ");
                    string? searchValue = Console.ReadLine();

                    if (string.IsNullOrWhiteSpace(searchValue))
                    {
                        Console.WriteLine("Enter a search value.");
                    }
                    else if (choice == "1")
                    {
                        var guest = guestRepository.SearchByEmail(searchValue);
                        if (guest != null)
                            guests.Add(guest);
                    }
                    else if (choice == "2")
                    {
                        guests = guestRepository.SearchByPhoneNumber(searchValue).ToList();
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice.");
                    }

                    if (guests.Count == 0)
                    {
                        Console.WriteLine("No guest selected.");
                        Console.ReadLine();
                        break;
                    }

                    for (int i = 0; i < guests.Count; i++)
                        Console.WriteLine($"{i + 1}: {guests[i].FirstName} {guests[i].LastName}");

                    Console.Write("Choose guest: ");
                    if (!int.TryParse(Console.ReadLine(), out int selected) ||
                        selected < 1 || selected > guests.Count)
                    {
                        Console.WriteLine("Invalid selection.");
                        Console.ReadLine();
                        break;
                    }

                    int guestId = guests[selected - 1].Id;

                    // Fortsätt med rum, datum och BookRoom. Går inte registrera ny gäst än
                    Console.Write("Start date (yyyy-MM-dd): ");
                    if (!DateTime.TryParseExact(
                        Console.ReadLine(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None,
                        out DateTime start))
                        {
                        Console.WriteLine("Invalid start date");
                        break; 
                        }

                        Console.Write("End date (yyyy-MM-dd): ");
                        if (!DateTime.TryParseExact(
                        Console.ReadLine(), "yyyy-MM-dd",
                        CultureInfo.InvariantCulture, DateTimeStyles.None,
                        out DateTime end))
                        {
                        Console.WriteLine("Invalid end date");
                        break; 
                        }

                        if (end <= start)
                    {
                        Console.WriteLine("End date must be after start date");
                        break;
                    }

                    try
                    {
                        var avaliableRooms = roomRepository.GetAvailable(start, end).ToList();
                        if (avaliableRooms.Count == 0)
                        {
                            Console.WriteLine("No available rooms for the selected dates.");
                        }
                        else
                        {
                            Console.WriteLine("Available rooms:");
                            foreach (var room in avaliableRooms)
                            {
                            Console.WriteLine($"{room.RoomNumber}: {room.Description}");
                            }
                            Console.WriteLine("Choose room number: ");

                            if (!int.TryParse(Console.ReadLine(), out int roomNumber) || !avaliableRooms.Any(room => room.RoomNumber == roomNumber))
                            {
                                Console.WriteLine("Invalid room selection");
                            }
                            else
                            {
                                decimal totalPrice = bookingRepository.BookRoom(guestId, roomNumber, start, end);
                                Console.WriteLine($"Booking successful, Total price: {totalPrice}");
                            }
                        }
                    }
                    catch (InvalidOperationException exception)
                    {
                        Console.WriteLine(exception.Message);
                    }
            
                    Console.WriteLine("Press Enter to continue...");
                    Console.ReadLine();
                }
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