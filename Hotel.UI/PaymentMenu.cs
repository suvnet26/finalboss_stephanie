class PaymentMenu : IMenuOption
{
    public void Run()
    {
        Console.Clear();

        Console.WriteLine("Payment Menu:");
        Console.WriteLine("1: Show All Payments");
        Console.WriteLine("2: Register Payment");
        Console.WriteLine("3: Show Payment For A Booking");
        Console.WriteLine("4: Back To Main Menu");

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

            default:
                Console.WriteLine("Invalid Option");
                break;
        }
    }

    public override string ToString()
    {
        return "[4] Payment Menu";
    }
}