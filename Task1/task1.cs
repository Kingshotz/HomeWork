using System;
class task1
{
    static void Main()
    {

        string userName = "someuser";
        string passWord = "somepassword";
        Console.WriteLine("Enter your Username:");
        string inputUserName = Console.ReadLine();
        Console.WriteLine("Enter your Password:");
        string inputPassWord = Console.ReadLine();
        if (inputUserName == userName && inputPassWord == passWord)
        {
            Console.WriteLine("Login Successful!");
        }
        else
        {
            Console.WriteLine("Invalid credentials!");
        }

    }
}