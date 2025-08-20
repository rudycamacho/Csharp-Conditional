using System;

public class Practice2
{
    public static void Main(string[] args)
    {
        Console.Write("Enter a number: ");
        int number = Convert.ToInt32(Console.ReadLine());

        if (number >= 0)
        {
            Console.WriteLine("The number " + number + " is positive.");
        }
        else
        {
            Console.WriteLine("The number " + number + " is negative.");
        }
    }
}