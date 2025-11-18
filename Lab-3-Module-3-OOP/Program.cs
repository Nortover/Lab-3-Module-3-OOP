using Lab_3_Module_3_OOP;

class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Menu part2Menu = new Menu();

        bool running = true;
        while (running)
        {
            Console.Clear();
            Console.WriteLine("ГОЛОВНЕ МЕНЮ ЛАБОРАТОРНОЇ РОБОТИ 3");
            Console.WriteLine("Оберіть, яку частину запустити:");
            Console.WriteLine("1. Частина 1");
            Console.WriteLine("2. Частина 2");
            Console.WriteLine("3. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    Part1exe.Run();
                    break;
                case "2":
                    part2Menu.MainMenu();
                    break;
                case "3":
                    running = false;
                    break;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть Enter...");
                    Console.ReadLine();
                    break;
            }
        }
    }
}