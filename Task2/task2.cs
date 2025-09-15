using System;
class task2
{
    static void Main()
    {
        Console.WriteLine("marks: (0–100)");
        int mark = Int32.Parse(Console.ReadLine());
        if (mark >= 90) { 
            Console.WriteLine("Grade: A+");
        } else if (mark >= 80) {
            Console.WriteLine("Grade: A");
        } else if (mark >= 70) {
            Console.WriteLine("Grade: B");
        }
        else
        {
            Console.WriteLine("Grade: C or below");
        }
    }
}