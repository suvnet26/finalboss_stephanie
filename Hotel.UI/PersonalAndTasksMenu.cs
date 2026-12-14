class PersonalAndTasksMenu : IMenuOption
{
    public void Run()
    {
        Console.Clear();

        Console.WriteLine("Personal And Tasks Menu:");
        Console.WriteLine("1: Show All Personal");
        Console.WriteLine("2: Add Personal");
        Console.WriteLine("3: Show Tasks For A Personal");
        Console.WriteLine("4: Add Task For A Personal");
        Console.WriteLine("5: Show All Tasks");
        Console.WriteLine("6: Update Task Status");
        Console.WriteLine("7: Back To Main Menu");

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

            case 6:
                break;

            case 7:
                break;

            default:
                Console.WriteLine("Invalid Option");
                break;
        }
    }

    public override string ToString()
    {
        return "[6] Personal And Tasks Menu";
    }
}