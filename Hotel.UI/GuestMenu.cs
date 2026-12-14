using Hotel.Infrastructure;

class GuestMenu(GuestRepository guestRepository) : IMenuOption
{
    public void Run()
    {
        Console.Clear();

        Console.WriteLine("Guest Menu:");
        Console.WriteLine("1: Show All Guests");
        Console.WriteLine("2: Add Guest");
        Console.WriteLine("3: Update Info About Guest");
        Console.WriteLine("4: Search Guest");
        Console.WriteLine("5: Back To Main Menu");

        Console.Write("Choice: ");
        var input = int.Parse(Console.ReadLine());

        switch (input)
        {
            case 1:
                var guests = guestRepository.GetAll();
                foreach (var guest in guests)
                    Console.WriteLine($"{guest.Id} {guest.FirstName} {guest.LastName}: {guest.Email}, {guest.PhoneNumber}");
                Console.WriteLine("Press Enter to continue...");
                Console.ReadLine();
                break;

            case 2:
                break;

            case 3:
                break;

            case 4:
                {
                    Console.WriteLine("1: Search for Guests Email");
                    Console.WriteLine("2: Search for Guests Phonenumber");
                    string? choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("Email: ");
                        string? email = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(email))
                        {
                            Console.WriteLine("Write an Email");
                        }
                        else
                        {
                            var guest = guestRepository.SearchByEmail(email);
                            if (guest == null)
                            {
                                Console.WriteLine("No guest found");
                            }
                            else
                            {
                                Console.WriteLine($"{guest.Id} {guest.FirstName} {guest.LastName}: {guest.Email}");
                            }
                        }
                    }
                    else if (choice == "2")
                    {
                        Console.Write("PhoneNumber: ");
                        string? phoneNumber = Console.ReadLine();

                        if (string.IsNullOrWhiteSpace(phoneNumber))
                        {
                            Console.WriteLine("Write a phoneNumber");
                        }
                        else
                        {
                            var matchingGuests = guestRepository.SearchByPhoneNumber(phoneNumber).ToList();
                            if (matchingGuests.Count == 0)
                            {
                                Console.WriteLine("No phoneNumber found");
                            }
                            foreach (var guest in matchingGuests)
                                Console.WriteLine($"{guest.Id} {guest.FirstName} {guest.LastName}: {guest.PhoneNumber}");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice");
                    }
                    Console.WriteLine("Press enter to continue...");
                    Console.ReadLine();
                }
                break;

            case 5:
                break;

            default:
                Console.WriteLine("Invalid Option");
                break;
        }
    }

    public override string ToString()
    {
        return "[3] Guest Menu";
    }
}