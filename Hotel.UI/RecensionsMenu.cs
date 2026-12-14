class RecensionsMenu : IMenuOption
{
    public void Run()
    {
        Console.Clear();

        Console.WriteLine("Recensions Menu:");
        Console.WriteLine("1: Show All Recensions");
        Console.WriteLine("2: Add Recension");
        Console.WriteLine("3: Show Recension For A Room");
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
        return "[5] Recensions Menu";
    }
}