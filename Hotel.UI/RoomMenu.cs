using Hotel.Infrastructure;

class RoomMenu(RoomRepository roomRepository) : IMenuOption
{
    public void Run()
    {
        Console.Clear();

        Console.WriteLine("Room Menu:");
        Console.WriteLine("1: Show All Rooms");
        Console.WriteLine("2: Show All Unoccupied Rooms");
        Console.WriteLine("3: Add Room");
        Console.WriteLine("4: Change Status Off Room");
        Console.WriteLine("5: Update Room");
        Console.WriteLine("6: Back To Main Menu");
        
        Console.Write("Choice: ");
        var input = int.Parse(Console.ReadLine());

        switch (input)
        {
            case 1:
            var rooms = roomRepository.GetAllAsync().GetAwaiter().GetResult();
            foreach (var room in rooms)
            Console.WriteLine($"Room {room.RoomNumber}: {room.Description}, available from {room.AvailableFrom}");          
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
        return "[1] Room Menu";
    }
}