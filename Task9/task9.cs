using System;   
class Program {
    static void Main() {
        Console.WriteLine("age:");
        int age = Int32.Parse(Console.ReadLine());
        if(age < 0)
        {
            Console.WriteLine("Invalid age");
        }
        else if(age <= 18)
        {
            Console.WriteLine("Not eligible to vote");
        }
        else { 
            Console.WriteLine("Eligible to vote");
        }
    }
}   