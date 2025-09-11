namespace keyboard_imput
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //North
            
            Console.WriteLine(" hello sir :)");
            Console.Write("wasts your name: ");
            string name = Console.ReadLine();

            Console.Write("whats your age: ");
            int age = int.Parse(Console.ReadLine());
           
            int currentYear = DateTime.Now.Year;


            int birthYear = currentYear - age;

            Console.WriteLine($"Hello {name}, you were born in {birthYear}.");

           
            
            Console.Write("first number ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("second number");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("third number");
            int num3 = int.Parse(Console.ReadLine());

            int total = num1 + num2 + num3;
            Console.WriteLine($"The total is: {total}");

            
            Console.WriteLine("distance");
            Console.Write("first distance ");
            double d1 = double.Parse(Console.ReadLine());

            Console.Write("second distance");
            double d2 = double.Parse(Console.ReadLine());

            Console.Write("third distance ");
            double d3 = double.Parse(Console.ReadLine());

            double average = (d1 + d2 + d3) / 3;
            Console.WriteLine($"The average distance is: {average} km");

            
            Console.WriteLine("hypotonuse");
            Console.Write("first leg of the triangle");
            double leg1 = double.Parse(Console.ReadLine());

            Console.Write("second leg of the triangle");
            double leg2 = double.Parse(Console.ReadLine());

            double hypotenuse = Math.Sqrt(leg1 * leg1 + leg2 * leg2);
            Console.WriteLine($"The hypotenuse is: {hypotenuse}");
        }
    }

}
    

    

