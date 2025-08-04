using System;

class Program
{
    static void Main(string[] args)
    {
        Console.Write("Enter your age: ");
        int age = int.Parse(Console.ReadLine());

        double ticketPrice;

        if (age <= 12 || age >= 65)
        {
            ticketPrice = 7.0;
        }
        else
        {
            ticketPrice = 10.0;
        }

        Console.WriteLine($"Your ticket price is: GHC{ticketPrice}");
        Console.ReadKey();
    }
}
