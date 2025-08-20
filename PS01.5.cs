using System;

public class Practice5
{
    public static void Main(string[] args)
    {
        Console.Write("Enter choice (A for Area, P for Perimeter, X for Exit): ");
        char choice = Convert.ToChar(Console.ReadLine().ToUpper());

        if (choice == 'A')
        {
            Console.Write("Enter radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());
            double area = 3.1416 * radius * radius;
            Console.WriteLine("Area of the circle: " + area);
        }
        else if (choice == 'P')
        {
            Console.Write("Enter radius: ");
            double radius = Convert.ToDouble(Console.ReadLine());
            double perimeter = 2 * 3.1416 * radius;
            Console.WriteLine("Perimeter of the circle: " + perimeter);
        }
        else if (choice == 'X')
        {
            Console.WriteLine("Exiting application...");
        }
        else
        {
            Console.WriteLine("Invalid choice.");
        }
    }
}
