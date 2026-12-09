namespace firstTask
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Question 1
            Console.Write("Enter your name: ");
            string name = Console.ReadLine();

            Console.WriteLine("Your name is: " + name);

            Console.WriteLine();

            // Question 2: Declare variables
            int age = 24;
            decimal price = 15.50m;
            char grade = 'A';
            bool isLoggedIn = true;
            string address = "Amman, Jordan";
            double temperature = 25.5;

            // Display variables
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Price: " + price);
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("Is Logged In: " + isLoggedIn);
            Console.WriteLine("Address: " + address);
            Console.WriteLine("Temperature: " + temperature);
        }
    }
}
