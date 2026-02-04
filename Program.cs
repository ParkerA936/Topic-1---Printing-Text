using Microsoft.VisualBasic;

namespace Topic_1___Printing_Text
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Arnett
            Console.WriteLine("Hello, World!");
            Console.ForegroundColor = ConsoleColor.White;
            //Console.WriteLine("My name is Parker Arnett");
            Console.WriteLine();
            Console.Write("Computers");
            Console.WriteLine(" Rules");

            Console.WriteLine("Press ENTER to continue");
            Console.ReadLine();
            Console.BackgroundColor = ConsoleColor.DarkBlue;
            Console.Clear();

            Console.WriteLine("I like Pizza");
            Console.ResetColor();
            
            Console.WriteLine("Press ENTER to continue");
            Console.ReadLine();
        }
    }
}