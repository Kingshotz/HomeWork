using System;
class Program {
    static void Main()
    {
        Console.WriteLine("Balance:");
        int balance = Int32.Parse(Console.ReadLine());
        Console.WriteLine("withdrawal amount:");
        int withdrawal = Int32.Parse(Console.ReadLine());
        if (balance < 0)
        {
            Console.WriteLine("Invalid withdrawal amoun");
        }
        else if (withdrawal > balance)
        {
            Console.WriteLine("Insufficient balance");
        }
        else
        {
            Console.WriteLine($"Withdrawal successful! Remaining balance:{balance - withdrawal}");
        }
    }
}