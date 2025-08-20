using System;

public class Practice1
{
    public static void Main(string[] args)
    {
        int number = Convert.ToInt32(Console.Read());
        if (number % 2 == 0){
            Console.WriteLine("The number " + number + " is even.");
        }
        
    }
}