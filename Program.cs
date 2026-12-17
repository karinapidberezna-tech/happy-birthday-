namespace HappyBirthday
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Enter your age: ");
            string age = Console.ReadLine();

            Console.WriteLine("Hello! Happy " + age + "th Birthday, " + name + "!" );
            Console.WriteLine("I wish you happiness and lots of MONEY!");

            Console.WriteLine("Please, choose your gift: ");
            Console.WriteLine("1. Chocolate");
            Console.WriteLine("2. Good mood :) ");
            Console.WriteLine("3. Secret surprise ");

            Console.WriteLine("Your choice: ");
            string choice = Console.ReadLine();
            
            if (choice == "1")
            {
                Console.WriteLine("Okay. I hope you like milk chocolate. ;)");
            }
            else if (choice == "2")
            {
                Console.WriteLine("Oh! Okay, I'll think about it.");
            }
            else if (choice == "3")
            {
                Console.WriteLine("Wow! You must like surprises!");
            }

            Console.WriteLine("Don't forget to send your choice to the person who created this program! ;)");

            Console.ReadKey();

            
        }
    }
}
