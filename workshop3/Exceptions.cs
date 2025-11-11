using System;

namespace Workshop3
{
    //Task 6:Try Catch Finally//

    class Exceptions
    {
        public void Number()
        {
            Console.Write("Enter a number: ");
            string input = Console.ReadLine();

            try
            {
                int num = int.Parse(input);
                Console.WriteLine("You entered: " + num);
            }
            catch (FormatException)
            {
                Console.WriteLine("Invalid number format");
            }
            finally
            {
                Console.WriteLine("Program Executed");
            }
        }

        public void Password()
        {
            Console.Write("Enter a password: ");
            string password = Console.ReadLine();

            try
            {
                if (password.Length < 6)
                    throw new Exception("Password must be at least 6 characters.");
                else
                    Console.WriteLine("Password satisfied the requirement");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
