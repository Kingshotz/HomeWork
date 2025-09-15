using System;

class Program
{
    static void Main()
    {
        Console.Write("Enter role (Manager/Developer/Other): ");
        string role = Console.ReadLine();

        Console.Write("Enter salary: ");
        int salary = Convert.ToInt32(Console.ReadLine());

        double bonusPercentage;

        if (role == "Manager")
        {
            if (salary > 2500)
                bonusPercentage = 0.15;
            else
                bonusPercentage = 0.10;
        }
        else if (role == "Developer")
        {
            if (salary > 2000)
                bonusPercentage = 0.12;
            else
                bonusPercentage = 0.08;
        }
        else
        {
            bonusPercentage = 0.05;
        }

        double bonus = salary * bonusPercentage;

        Console.WriteLine($"Role: {role}, Salary: {salary}, Bonus: {bonus}");
    }
}
