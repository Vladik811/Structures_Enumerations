internal class Program
{
    public static void Print(string str, int color)
    {
        switch (color)
        {
            case 1:
                Console.ForegroundColor = ConsoleColor.Red;
                break;
            case 2:
                Console.ForegroundColor = ConsoleColor.Yellow;
                break;
            case 3:
                Console.ForegroundColor = ConsoleColor.White;
                break;
            case 4:
                Console.ForegroundColor = ConsoleColor.Green;
                break;
            case 5:
                Console.ForegroundColor = ConsoleColor.Blue;
                break;
            case 6:
                Console.ForegroundColor = ConsoleColor.Magenta;
                break;
        }
        Console.WriteLine(str);
        Console.ForegroundColor= ConsoleColor.White;
    }
    private static void Main(string[] args)
    {
        string str = "";
        Console.Write("Enter str: ");
        str = Console.ReadLine();
        int color = -1;
        Console.WriteLine("1 - Red");
        Console.WriteLine("2 - Yellow");
        Console.WriteLine("3 - White");
        Console.WriteLine("4 - Green");
        Console.WriteLine("5 - Blue");
        Console.WriteLine("6 - Magenta");
        Console.Write("Select color: ");
        color = Convert.ToInt32(Console.ReadLine());

        if (color <= 0 || color > 8)
        {
            Console.WriteLine("Error 432, choice should be from zero to hero");
        }
        Print(str, color);
    }
}