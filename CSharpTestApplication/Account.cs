using System;

namespace CSharpTestApplication
{
     
    /// Abstract base class representing a bank account
    /// Demonstrates abstraction and encapsulation
    public abstract class Account
    {
        // Private fields with public properties for encapsulation
        private string _accountNumber;
        private string _owner;
        private decimal _balance;

        // Public properties with validation
        public string AccountNumber
        {
            get { return _accountNumber; }
            set { _accountNumber = value; }
        }

        public string Owner
        {
            get { return _owner; }
            set { _owner = value; }
        }

        public decimal Balance
        {
            get { return _balance; }
            protected set { _balance = value; }
        }

        // Constructor
        public Account(string accountNumber, string owner, decimal initialBalance = 0)
        {
            AccountNumber = accountNumber;
            Owner = owner;
            Balance = initialBalance;
        }

         
        /// Deposit money into the account
        public virtual void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Successfully deposited ${amount:F2}. New balance: ${Balance:F2}");
            }
            else
            {
                Console.WriteLine("Invalid deposit amount. Amount must be greater than zero.");
            }
        }

         
        /// Withdraw money from the account
        /// Uses if-else statement to check for sufficient balance
        public virtual void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Invalid withdrawal amount. Amount must be greater than zero.");
            }
            else if (amount > Balance)
            {
                Console.WriteLine($"Insufficient funds. Current balance: ${Balance:F2}");
            }
            else
            {
                Balance -= amount;
                Console.WriteLine($"Successfully withdrew ${amount:F2}. New balance: ${Balance:F2}");
            }
        }

         
        /// Abstract method that must be implemented by derived classes
        /// Demonstrates abstraction
        public abstract void DisplayAccountType();

         
        /// Display account information
        public virtual void DisplayAccountInfo()
        {
            Console.WriteLine($"Account: {AccountNumber} | Owner: {Owner} | Balance: ${Balance:F2}");
        }
    }
}