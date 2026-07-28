using System;
using System.Collections.Generic;

class Expense
{
    public string Category { get; set; }
    public double Amount { get; set; }

    public Expense(string category, double amount)
    {
        Category = category;
        Amount = amount;
    }
}

class Program
{
    static List<Expense> expenses = new List<Expense>();

    static void Main(string[] args)
    {
        int choice;

        do
        {
            Console.WriteLine("\n===============================");
            Console.WriteLine(" EXPENSE TRACKING SYSTEM");
            Console.WriteLine("===============================");
            Console.WriteLine("1. Add Expense");
            Console.WriteLine("2. View Expenses");
            Console.WriteLine("3. Calculate Total Expense");
            Console.WriteLine("4. Exit");
            Console.Write("Enter your choice: ");

            try
            {
                choice = Convert.ToInt32(Console.ReadLine());

                switch (choice)
                {
                    case 1:
                        AddExpense();
                        break;

                    case 2:
                        ViewExpenses();
                        break;

                    case 3:
                        CalculateTotal();
                        break;

                    case 4:
                        Console.WriteLine("Thank You!");
                        break;

                    default:
                        Console.WriteLine("Invalid Choice!");
                        break;
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("Please enter a valid numeric choice.");
                choice = 0;
            }

        } while (choice != 4);
    }

    static void AddExpense()
    {
        try
        {
            Console.Write("Enter Expense Category: ");
            string category = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(category))
            {
                throw new Exception("Category cannot be empty.");
            }

            Console.Write("Enter Expense Amount: ");
            double amount = Convert.ToDouble(Console.ReadLine());

            if (amount <= 0)
            {
                throw new Exception("Amount must be greater than 0.");
            }

            expenses.Add(new Expense(category, amount));

            Console.WriteLine("Expense Added Successfully!");
        }
        catch (FormatException)
        {
            Console.WriteLine("Invalid amount! Please enter a numeric value.");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }

    static void ViewExpenses()
    {
        if (expenses.Count == 0)
        {
            Console.WriteLine("No expenses found.");
            return;
        }

        Console.WriteLine("\n------ Expense List ------");
        Console.WriteLine("Category\tAmount");

        foreach (Expense e in expenses)
        {
            Console.WriteLine($"{e.Category}\t\t{e.Amount}");
        }
    }

    static void CalculateTotal()
    {
        double total = 0;

        foreach (Expense e in expenses)
        {
            total += e.Amount;
        }

        Console.WriteLine("Total Expense = " + total);
    }
}