using System;

namespace LoginSystemApp
{
    class Program
    {
        static void Main(string[] args)
        {
            LoginSystem system = new LoginSystem();

            while (true)
            {
                try
                {
                    Console.Write("\nUsername: ");
                    string name = Console.ReadLine();
                    Console.Write("Password: ");
                    string pass = Console.ReadLine();

                    system.Login(name, pass);
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.Message);
                    if (ex is AccountLockedException) break;
                }
            }
            Console.ReadKey();
        }
    }
}