using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    internal class BankAccount
    {
        // Private fields
        private string accountNumber;
        private double balance;

        // Public property: AccountNumber (get only)
        public string AccountNumber
        {
            get { return accountNumber; }
        }

        // Public property: Balance (get + private set)
        public double Balance
        {
            get { return balance; }
            private set
            {
                if (value > 0)   // requirement: no zero or negative value allowed
                    balance = value;
                else
                    Console.WriteLine("Balance must be greater than 0.");
            }
        }

        // Constructor
        public BankAccount(string accNumber, double initialBalance)
        {
            accountNumber = accNumber;
            Balance = initialBalance; // uses property validation
        }

        // Deposit method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
            else
            {
                Console.WriteLine("Deposit amount must be greater than 0.");
            }
        }

        // Withdraw method
        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Withdraw amount must be greater than 0.");
            }
            else if (amount > balance)
            {
                Console.WriteLine("Insufficient balance for withdrawal.");
            }
            else
            {
                balance -= amount;
                Console.WriteLine($"Withdrawn: {amount}");
            }
        }
    }
}