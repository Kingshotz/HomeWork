using System;

class task8 {
    static void Main()
    {
        Console.WriteLine("First Number:");
        int a = Int32.Parse(Console.ReadLine());
        Console.WriteLine("Second Number:");
        int b = Int32.Parse(Console.ReadLine());
        Console.WriteLine("operator:\"+\", \"-\", \"*\", \"/\"");
        string op = Console.ReadLine();
        if(op == "+")
        {
            Console.WriteLine($"Result: {a+b}");
        }
        else if(op == "-")
        {
            Console.WriteLine($"Result: {a-b}");
        }
        else if(op == "*")
        {
            Console.WriteLine($"Result: {a*b}");
        }
        else if(op == "/")
        {
            if(b == 0)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            else
            {
                Console.WriteLine($"Result: {(double)a/b}");
            }
        }
        else
        {
            Console.WriteLine("Invalid operator");
        }
    }
}