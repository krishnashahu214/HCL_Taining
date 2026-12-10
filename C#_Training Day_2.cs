//C# Training Day 2


//Code #3



using System;

enum Choice
{
    Exit = 0,
    InsertData = 1,
    DisplayData = 2,
    Deposit = 3,
    Withdraw = 4,
    Interest = 5
}

enum PriorChoice
{
    Exit = 0,
    SavingsAccount = 1,
    CurrentAccount = 2
}

abstract class BankAccount
{
    private int cust_id;
    private string cust_name;
    private string city;
    private long account_no;

    protected double balance;

    public void InputData(int cust_id, string cust_name,
                          string city, long account_no)
    {
        this.cust_id = cust_id;
        this.cust_name = cust_name;
        this.city = city;
        this.account_no = account_no;
    }

    public void DisplayData()
    {
        Console.WriteLine("\n----- Customer Details -----");
        Console.WriteLine("Customer ID     : " + cust_id);
        Console.WriteLine("Customer Name   : " + cust_name);
        Console.WriteLine("City            : " + city);
        Console.WriteLine("Account Number  : " + account_no);
        Console.WriteLine("Balance         : " + balance);
    }

    public abstract void Deposit(int amount);
    public abstract void Withdraw(int amount);
    public abstract void CalculateInterest();
}

class SavingsAccount : BankAccount
{
    private const int InterestRate = 4;

    public override void Deposit(int amount)
    {
        balance += amount;
        Console.WriteLine("Deposit Successful");
    }

    public override void Withdraw(int amount)
    {
        if (balance - amount < 1000)
        {
            Console.WriteLine(
                "Minimum balance of 1000 must be maintained");
            return;
        }

        balance -= amount;
        Console.WriteLine("Withdrawal Successful");
    }

    public override void CalculateInterest()
    {
        double interest = balance * InterestRate / 100.0;

        Console.WriteLine(
            $"Interest at {InterestRate}% = {interest}");
    }
}

class CurrentAccount : BankAccount
{
    private const int InterestRate = 2;

    public override void Deposit(int amount)
    {
        balance += amount;
        Console.WriteLine("Deposit Successful");
    }

    public override void Withdraw(int amount)
    {
        if (balance - amount < 500)
        {
            Console.WriteLine(
                "Minimum balance of 500 must be maintained");
            return;
        }

        balance -= amount;
        Console.WriteLine("Withdrawal Successful");
    }

    public override void CalculateInterest()
    {
        double interest = balance * InterestRate / 100.0;

        Console.WriteLine(
            $"Interest at {InterestRate}% = {interest}");
    }
}

class Program
{
    static int id = 1;

    static BankAccount obj;

    static void SecondaryChoice()
    {
        Choice choice;

        do
        {
            Console.WriteLine("\n====== ACCOUNT MENU ======");
            Console.WriteLine("1. Input Customer Data");
            Console.WriteLine("2. Show Customer Data");
            Console.WriteLine("3. Deposit");
            Console.WriteLine("4. Withdraw");
            Console.WriteLine("5. Calculate Interest");
            Console.WriteLine("0. Exit");

            Console.Write("Enter Choice: ");
            choice = (Choice)int.Parse(Console.ReadLine());

            switch (choice)
            {
                case Choice.InsertData:
                    InsertData();
                    break;

                case Choice.DisplayData:
                    obj.DisplayData();
                    break;

                case Choice.Deposit:
                    PutAmount();
                    break;

                case Choice.Withdraw:
                    TakeAmount();
                    break;

                case Choice.Interest:
                    obj.CalculateInterest();
                    break;

                case Choice.Exit:
                    Console.WriteLine("Returning...");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (choice != Choice.Exit);
    }

    static void InsertData()
    {
        Console.Write("Enter Customer Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter City: ");
        string city = Console.ReadLine();

        Console.Write("Enter Account Number: ");
        long acc = long.Parse(Console.ReadLine());

        obj.InputData(id++, name, city, acc);

        Console.WriteLine("Customer Added Successfully");
    }

    static void PutAmount()
    {
        Console.Write("Enter Amount To Deposit: ");
        int amount = int.Parse(Console.ReadLine());

        obj.Deposit(amount);
    }

    static void TakeAmount()
    {
        Console.Write("Enter Amount To Withdraw: ");
        int amount = int.Parse(Console.ReadLine());

        obj.Withdraw(amount);
    }

    static void Main(string[] args)
    {
        PriorChoice priorChoice;

        do
        {
            Console.WriteLine("\n====== BANK MENU ======");
            Console.WriteLine("1. Savings Account");
            Console.WriteLine("2. Current Account");
            Console.WriteLine("0. Exit");

            Console.Write("Enter Choice: ");

            priorChoice =
                (PriorChoice)int.Parse(Console.ReadLine());

            switch (priorChoice)
            {
                case PriorChoice.SavingsAccount:
                    obj = new SavingsAccount();
                    SecondaryChoice();
                    break;

                case PriorChoice.CurrentAccount:
                    obj = new CurrentAccount();
                    SecondaryChoice();
                    break;

                case PriorChoice.Exit:
                    Console.WriteLine("Thank You!");
                    break;

                default:
                    Console.WriteLine("Invalid Choice");
                    break;
            }

        } while (priorChoice != PriorChoice.Exit);
    }
}