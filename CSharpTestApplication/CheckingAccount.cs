using System;

namespace CSharpTestApplication
{
     
    /// CheckingAccount class that inherits from Account
    /// Demonstrates inheritance and method overriding
     
    public class CheckingAccount : Account
    {
        // Constructor that calls base class constructor
        public CheckingAccount(string accountNumber, string owner, decimal initialBalance = 0)
            : base(accountNumber, owner, initialBalance)
        {
        }

         
        /// Override abstract method from base class
        /// Demonstrates polymorphism
         
        public override void DisplayAccountType()
        {
            Console.WriteLine("Account Type: Checking Account");
        }

        public void DisplayDetails()
        {
            Console.WriteLine("\n--- Account Details ---");
            Console.WriteLine($"Account Holder: {Owner}");
            Console.WriteLine($"Account Number: {AccountNumber}");
            DisplayAccountType(); 
            Console.WriteLine($"Current Balance: {Balance:C}"); // Using currency format specifier
            Console.WriteLine("-----------------------\n");
        }


        /// Override deposit method with checking-specific logic
        public override void Deposit(decimal amount)
        {
            // First, perform the base logic to update the balance
            base.Deposit(amount);
            // Then, output a formal confirmation message
            Console.WriteLine($"Transaction: Deposit of {amount:C} processed for Account {AccountNumber}.");
            Console.WriteLine($"New Balance: {Balance:C}");
        }

         
        /// Overrides the base withdraw method to provide a formal transaction record.
         
        public override void Withdraw(decimal amount)
        {
            // Perform the base logic first
            base.Withdraw(amount);
            // Output a formal confirmation message
            Console.WriteLine($"Transaction: Withdrawal of {amount:C} processed for Account {AccountNumber}.");
            Console.WriteLine($"New Balance: {Balance:C}");
        }
    }
}