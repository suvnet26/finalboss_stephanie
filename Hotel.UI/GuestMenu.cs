class GuestMenu : IMenuOption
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
            break; 
            
            case 2:
            break;

            case 3:
            break;

            case 4:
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