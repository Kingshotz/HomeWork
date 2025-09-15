using System;
class Program {
    static void Main() {
        Console.WriteLine("Score:");
        int score = Int32.Parse(Console.ReadLine());
        if(score >=50)
        {
            Console.WriteLine("Pass");
        }
        else
        {
            Console.WriteLine("Fail");
        }
    }
}