using System;
using System.Diagnostics.Metrics;

internal class Program
{
    static string emailAddress; // User email

    static void Main(string[] args)
    {
        EmailValidation();   // Input email
        SecurityAccess();    // Check pin
    }


    // Asks the user to enter an email and checks basic validity
    static void EmailValidation()
    {
        Console.WriteLine("Welcome to the job agency");

        while (true)
        {
            Console.Write("Please enter your email address >> ");
            emailAddress = Console.ReadLine();

            // Minimal validation: must contain email -- "@" and "."   
            if (!string.IsNullOrWhiteSpace(emailAddress) && emailAddress.Contains("@") && emailAddress.Contains("."))
                    break;

            Console.WriteLine("Invalid email, must contain email (e.g. @.gmail.com) Please retry");
        }
    }


    // Gives the user 3 attempts to enter the correct PIN (5644)
    static void SecurityAccess()
    {
        int PIN = 0;
        int Counts = 0;

        while (PIN != 5644 && Counts < 3)
        {
            Console.Write("Please enter your pin number to continue >> ");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out PIN))
            {
                Console.WriteLine("Error: Please enter a 4-digit pin number");
                continue;
            }

            Counts++;
            if (PIN != 5644 && Counts < 3)
                Console.WriteLine("Incorrect pin, try again");
        }

        if (PIN == 5644)
            Salaries();
        else
        {
            Console.WriteLine(emailAddress.ToUpper());
            Console.WriteLine("Invalid pin number entered 3 times, no access allowed");
        }
    }


    // Collects monthly salaries for 12 months and calculates total and average
    static void Salaries()
    {
        double totalSalary = 0;

        Console.WriteLine("To start with we require you to enter your monthly salaries");

        for (int month = 1; month <= 12; month++)
        {
            double monthSalary;
            while (true)
            {
                Console.Write($"Please enter your salary for month {month} >> ");
                string input = Console.ReadLine();

                if (double.TryParse(input, out monthSalary) && monthSalary >= 0)
                    break;
                else
                    Console.WriteLine("Invalid salary entered");
            }
            totalSalary += monthSalary;
        }

        double avgSalary = totalSalary / 12;
        Display(totalSalary, avgSalary);
    }


    // Displays salaries
    static void Display(double totalSalary, double avgSalary)
    {
        Console.WriteLine("**********************************************************************************");
        Console.WriteLine(emailAddress.ToUpper());
        Console.WriteLine($"Total Salary: £{totalSalary:F2}");
        Console.WriteLine($"Average Salary: £{avgSalary:F2}");
        Console.WriteLine("**********************************************************************************");
    }
}