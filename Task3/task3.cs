using System;
class Program {
    static void Main() {
        Console.WriteLine("Enter Amount:");
        int amount = Int32.Parse(Console.ReadLine());
        if (amount > 1000)
        {
            Console.WriteLine($"You got 10% discount and have to pay {amount*0.9}");
        }
        else
        {
            Console.WriteLine($"You got 5% discount and have to pay {amount * 0.95}");
        }
    }
}