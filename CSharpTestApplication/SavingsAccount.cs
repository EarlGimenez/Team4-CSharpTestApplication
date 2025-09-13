using System;

namespace CSharpTestApplication
{
     
    /// SavingsAccount class that inherits from Account
    /// Demonstrates inheritance and method overriding
    public class SavingsAccount : Account
    {
        // Constructor that calls base class constructor
        public SavingsAccount(string accountNumber, string owner, decimal initialBalance = 0)
            : base(accountNumber, owner, initialBalance)
        {
        }

         
        /// Override abstract method from base class
        /// Demonstrates polymorphism
        public override void DisplayAccountType()
        {
            Console.WriteLine("Account Type: Savings Account");
        }

         
        /// Override deposit method with savings-specific logic
        public override void Deposit(decimal amount)
        {
            Console.Write("Savings Account - ");
            base.Deposit(amount);
        }

         
        /// Override withdraw method with savings-specific logic
        public override void Withdraw(decimal amount)
        {
            Console.Write("Savings Account - ");
            base.Withdraw(amount);
        }
    }
}