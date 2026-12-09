using System;

namespace ConsoleApp1
{
    class BankAccount
    {
        public int AccountNumber { get; private set; }
        public string Name { get; private set; }
        public double Balance { get; private set; }

        public BankAccount(int accountNumber, string name, double initialDeposit)
        {
            AccountNumber = accountNumber;
            Name = name;
            Balance = initialDeposit;
        }

        public void Deposit(double amount)
        {
            Balance += amount;
        }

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