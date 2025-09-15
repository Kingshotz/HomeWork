using System;   
class Program {
    static void Main() {
        Console.WriteLine("signal (\"Red\", \"Yellow\", \"Green\")");
        string signal = Console.ReadLine();
        if(signal == "Red")
        {
            Console.WriteLine("Stop");
        }
        else if(signal == "Yellow")
        {
            Console.WriteLine("Get Ready");
        }
        else if(signal == "Green")
        {
            Console.WriteLine("Go");
        }
        else
        {
            Console.WriteLine("Invalid Signal");
        }
    }
}