using System;
class Program{
    static void Main(){

        String userName = "someuser";
        String passWord = "somepassword";
        Console.WriteLine("Enter your Username:");
        String inputUserName = Console.ReadLine();
        Console.WriteLine("Enter your Password:");
        String inputPassWord = Console.ReadLine();
        if(inputUserName == userName && inputPassWord == passWord){
            Console.WriteLine("Login Successful!");
        } else {
            Console.WriteLine("Invalid credentials!");
        }

    }
}