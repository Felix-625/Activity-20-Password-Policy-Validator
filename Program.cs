using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_20
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            // Ask user toenter the password
            Console.Write("Enter your password: ");
            string password = Console.ReadLine();

            bool isValid = true;

            // Check for minimum length
            if (password.Length < 8)
            {
                Console.WriteLine("Password must be at least 8 characters long.");
                isValid = false;
            }

            // Check for at least one digit
            bool hasDigit = false;
            foreach (char c in password)
            {
                if (char.IsDigit(c))
                {
                    hasDigit = true;
                    break;
                }
            }

            if (!hasDigit)
            {
                Console.WriteLine("Password must contain at least one number.");
                isValid = false;
            }

            // Check for at least one uppercase letter
            bool hasUpper = false;
            foreach (char c in password)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                    break;
                }
            }

            if (!hasUpper)
            {
                Console.WriteLine("Password must contain at least one uppercase letter.");
                isValid = false;
            }

            // Final result
            if (isValid)
            {
                Console.WriteLine("Valid password");
            }
        }
    }
}
