namespace keyboard_imput
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter your name, age and year of birth");
            string name = Console.ReadLine();

            string age =  Console.ReadLine();
            string year =  Console.ReadLine();

            Console.WriteLine($"Hello {name}, you are {age} years old and you were born in {year}");

        }
    }
}
    

