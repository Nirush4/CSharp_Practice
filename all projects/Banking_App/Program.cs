using System; // Provides basic console I/O (Console.WriteLine, Console.ReadLine)
using System.Collections.Generic; // Provides generic collections like Dictionary<TKey, TValue>

namespace Banking_App // Groups related classes under one project namespace
{
    internal class Program // Entry-point class for the console application
    {
        static void Main(string[] args) // Program execution starts here
        {
            // Bank Account App
            Console.WriteLine("Welcome to the Simple Banking System!");

            // Stores all accounts in memory using AccountNumber as the key and BankAccount as the value
            Dictionary<int, BankAccount> accounts = new Dictionary<int, BankAccount>();

            // Controls the main menu loop until the user chooses to exit
            bool keepRunning = true;

            while (keepRunning)
            {
                // Display menu options to the user
                Console.WriteLine("\nSelect an option:");
                Console.WriteLine("1. Create Account");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Check Balance");
                Console.WriteLine("5. Exit");

                // Read user input from the console and route to the matching action
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        CreateAccount(accounts);
                        break;
                    case "2":
                        Deposit(accounts);
                        break;
                    case "3":
                        Withdraw(accounts);
                        break;
                    case "4":
                        CheckBalance(accounts);
                        break;
                    case "5":
                        // Stop the while loop and exit the app
                        keepRunning = false;
                        Console.WriteLine("Thank you for using the Simple Banking System. Goodbye!");
                        break;
                    default:
                        // Handle any input other than "1" through "5"
                        Console.WriteLine("Invalid option. Please try again.");
                        break;
                }
            }
        }

        // Prompts for holder name and initial deposit, then adds a new account to the dictionary
        static void CreateAccount(Dictionary<int, BankAccount> accounts)
        {
            Console.WriteLine("\nEnter your name:");
            string name = Console.ReadLine();

            Console.WriteLine("Enter an initial deposit amount:");
            double initialDeposit = GetValidAmount(); // Ensures a positive number is entered

            // Generate the next sequential account number based on current count
            int accountNumber = accounts.Count + 1;
            accounts[accountNumber] = new BankAccount(accountNumber, name, initialDeposit);

            Console.WriteLine($"Account created successfully! Your account number is {accountNumber}.");
        }

        // Finds an existing account and adds a validated deposit amount to its balance
        static void Deposit(Dictionary<int, BankAccount> accounts)
        {
            Console.WriteLine("\nEnter your account number:");
            int accountNumber = GetValidAccountNumber(accounts);

            Console.WriteLine("Enter the amount to deposit:");
            double amount = GetValidAmount();

            accounts[accountNumber].Deposit(amount);
            Console.WriteLine($"Deposit successful! New balance: {accounts[accountNumber].Balance}");
        }

        // Finds an existing account and attempts to withdraw a validated amount
        static void Withdraw(Dictionary<int, BankAccount> accounts)
        {
            Console.WriteLine("\nEnter your account number:");
            int accountNumber = GetValidAccountNumber(accounts);

            Console.WriteLine("Enter the amount to withdraw:");
            double amount = GetValidAmount();

            // Withdraw returns true if enough funds exist, or false if balance is too low
            if (accounts[accountNumber].Withdraw(amount))
            {
                Console.WriteLine($"Withdrawal successful! New balance: {accounts[accountNumber].Balance}");
            }
            else
            {
                Console.WriteLine("Insufficient funds. Withdrawal failed.");
            }
        }

        // Displays the account holder's name and current balance for a valid account number
        static void CheckBalance(Dictionary<int, BankAccount> accounts)
        {
            Console.WriteLine("\nEnter your account number:");
            int accountNumber = GetValidAccountNumber(accounts);

            Console.WriteLine($"Account Holder: {accounts[accountNumber].Name}");
            Console.WriteLine($"Account Balance: {accounts[accountNumber].Balance}");
        }

        // Loops until the user types a valid number strictly greater than 0
        static double GetValidAmount()
        {
            while (true)
            {
                // double.TryParse safely checks if text is a valid double without throwing an exception
                if (double.TryParse(Console.ReadLine(), out double amount) && amount > 0)
                {
                    return amount;
                }
                else
                {
                    Console.WriteLine("Invalid amount. Please enter a positive number:");
                }
            }
        }

        // Loops until the user enters an integer account number that exists in 'accounts'
        static int GetValidAccountNumber(Dictionary<int, BankAccount> accounts)
        {
            while (true)
            {
                if (int.TryParse(Console.ReadLine(), out int accountNumber) && accounts.ContainsKey(accountNumber))
                {
                    return accountNumber;
                }
                else
                {
                    Console.WriteLine("Invalid account number. Please try again:");
                }
            }
        }
    }

    // Represents an individual bank account and protects state changes via methods
    class BankAccount
    {
        // 'private set' means outside code can read these properties, but only BankAccount can change them
        public int AccountNumber { get; private set; }
        public string Name { get; private set; }
        public double Balance { get; private set; }

        // Constructor initializes a new BankAccount instance with starting values
        public BankAccount(int accountNumber, string name, double initialDeposit)
        {
            AccountNumber = accountNumber;
            Name = name;
            Balance = initialDeposit;
        }

        // Increases the account balance by the deposited amount
        public void Deposit(double amount)
        {
            Balance += amount;
        }

        // Deducts 'amount' only if sufficient funds are available; returns whether it succeeded
        public bool Withdraw(double amount)
        {
            if (amount <= Balance)
            {
                Balance -= amount;
                return true;
            }
            return false;
        }
    }
}