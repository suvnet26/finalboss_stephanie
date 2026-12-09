
using Hotel.Core;
using Hotel.Infrastructure;
using System;

DotNetEnv.Env.TraversePath().Load();

var connectionString = Environment.GetEnvironmentVariable("FINALBOSS_CONNECTION_STRING");
if (string.IsNullOrWhiteSpace(connectionString))
    throw new InvalidOperationException("FINALBOSS_CONNECTION_STRING saknas i .env.");

var db = new SqlDbConnection(connectionString);
var bookingRepository = new BookingRepository(db);
var roomRepository = new RoomRepository(db);

Console.WriteLine("WELCOME TO HOTEL MANAGEMENT");
Console.WriteLine("---------------------------");

/*HotelService hotelService = new(new SQLRepository());
BookingService bookingService = new(new SQLRepository());*/

IMenuOption[] options = [
    new RoomMenu(roomRepository),
    new BookingMenu(bookingRepository),
    new GuestMenu(),
    new PaymentMenu(),
    new RecensionsMenu(),
    new PersonalAndTasksMenu()
];

while (true)
{
    Console.Clear();

    for (int i = 0; i < options.Length; i++)
    {
        Console.WriteLine(options[i]);
    }
    Console.WriteLine($"{options.Length + 1}. End");
    Console.Write("Choice: ");

    var input = int.Parse(Console.ReadLine() ?? "0");

    if (input == options.Length + 1)
        break;

    if (input > 0 && input <= options.Length)
        options[input - 1].Run();
    else
        Console.WriteLine("Invalid Option!");
}
