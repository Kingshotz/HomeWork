using System;
class Program {
    static void Main() {
        Console.WriteLine("Enter Number: (1-7)");
        int numbmer = Int32.Parse(Console.ReadLine());
        if(numbmer == 1)
        {
            Console.WriteLine("Monday");
        }else if(numbmer == 2)
        {
            Console.WriteLine("Tuesday");
        }
        else if (numbmer == 3)
        {
            Console.WriteLine("Wednesday");
        }
        else if (numbmer == 4)
        {
            Console.WriteLine("Thursday");
        }
        else if (numbmer == 5)
        {
            Console.WriteLine("Friday");
        }
        else if (numbmer == 6)
        {
            Console.WriteLine("Saturday");
        }
        else if (numbmer == 7)
        {
            Console.WriteLine("Sunday");
        }
        else
        {
            Console.WriteLine("Invalid Number");
        }
    }
}