namespace practice
{
    class Program
    {
        static void Main()
        {
            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("Task 1");
            Console.ForegroundColor = ConsoleColor.White;
            int space = 0;
            char ch;
            Console.Write("Enter symbols. To end entering press dot :: ");
            do
            {
                ch = Console.ReadKey().KeyChar;

                if (ch == ' ')
                {
                    space++;
                }

            } while (ch != '.');

            Console.WriteLine();
            Console.WriteLine("Amount of spaces :: " + space);

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n\nTask 2");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("Enter six-digit number :: ");
            int num = int.Parse(Console.ReadLine());

            int a = num / 100000;
            int b = (num / 10000) % 10;
            int c = (num / 1000) % 10;
            int d = (num / 100) % 10;
            int e = (num / 10) % 10;
            int f = num % 10;

            if (a + b + c == d + e + f)
                Console.WriteLine("You have a lucky ticket ! :)");
            else
                Console.WriteLine("You have an unlucky ticket ! :(");

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n\nTask 3");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("Enter first number :: ");
            int A = int.Parse(Console.ReadLine());
            Console.Write("Enter second number :: ");
            int B = int.Parse(Console.ReadLine());

            for (int i = A; i <= B; i++)
            {
                for (int j = 0; j < i; j++)
                {
                    Console.Write(i + " ");
                }
                Console.WriteLine();
            }

            Console.ForegroundColor = ConsoleColor.Magenta;
            Console.WriteLine("\n\nTask 4");
            Console.ForegroundColor = ConsoleColor.White;

            Console.Write("Enter number :: ");
            int N = int.Parse(Console.ReadLine());

            char[] rev = N.ToString().ToCharArray();
            Array.Reverse(rev);

            Console.WriteLine("Reversed number :: " + new string(rev));
            


        }
    }
}
