using System;
using System.Collections.Generic;
using System.Linq;
namespace CSharpTestApplication
{
     
    /// SimpleBankingSystem class that manages all banking operations
    /// Demonstrates various programming concepts and loops
     
    public class SimpleBankingSystem
    {
        // List to store all accounts - demonstrates collections and polymorphism
        private List<Account> accounts;

        // Constructor
        public SimpleBankingSystem()
        {
            accounts = new List<Account>();
            InitializeSampleAccounts();
        }

        /// Initialize sample accounts as per requirements
        /// Creates 2 CheckingAccounts and 2 SavingsAccounts
         
        private void InitializeSampleAccounts()
        {
            // Create 2 Checking Accounts
            accounts.Add(new CheckingAccount("CHK001", "John Doe", 1500.00m));
            accounts.Add(new CheckingAccount("CHK002", "Jane Smith", 2000.50m));

            // Create 2 Savings Accounts
            accounts.Add(new SavingsAccount("SAV001", "Bob Johnson", 5000.00m));
            accounts.Add(new SavingsAccount("SAV002", "Alice Brown", 3500.75m));
        }

         
        /// Main menu loop using do-while loop as required
         
        public void RunBankingSystem()
        {
            bool exitSystem = false;

            // Do-while loop to keep showing menu until user chooses to exit
            do
            { 
                DisplayMainMenu();
                string choice = Console.ReadLine();

                // Switch statement for menu choices as required
            
                    switch (choice)
                    {
                        case "1":
                            DepositMoney();
                            break;
                        case "2":
                            WithdrawMoney();
                            break;
                        case "3":
                            ShowAllAccounts();
                            break;
                        case "4":
                            DemonstratePolymorphism();
                            break;
                        case "5":
                            exitSystem = true;
                            Console.WriteLine("Thank you for using SimpleBankingSystem!");
                            break;
                        default:
                            Console.WriteLine("Invalid choice. Please select 1-5.");
                            break;
                    }
                
                if (!exitSystem)
                {
                    Console.WriteLine("\nPress any key to continue...");
                    Console.ReadKey();
                }

            } while (!exitSystem);
        }

         
        /// Display the main menu
         
        private void DisplayMainMenu()
        {

            Console.Clear();
            Thread.Sleep(200); 
            Console.WriteLine("=== SIMPLE BANKING SYSTEM ===");
            Console.WriteLine("1. Deposit Money");
            Console.WriteLine("2. Withdraw Money");
            Console.WriteLine("3. Show All Accounts");
            Console.WriteLine("4. Demonstrate Account Types (Polymorphism)");
            Console.WriteLine("5. Exit");
            Console.WriteLine("==============================");
            Console.Write("Please select an option (1-5): ");
        }

         
        /// Handle deposit operation with input validation using while loop
         
        private void DepositMoney()
        {
            Console.Clear();
            Thread.Sleep(200);
            Console.WriteLine("=== DEPOSIT MONEY ===");
            
            Account selectedAccount = SelectAccount();
            if (selectedAccount != null)
            {
                decimal amount = 0;
                bool validAmount = false;

                // While loop for input validation on deposit amounts as required
                while (!validAmount)
                {
                    Console.Write("Enter deposit amount: $");
                    string input = Console.ReadLine();

                    if (decimal.TryParse(input, out amount) && amount > 0)
                    {
                        validAmount = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount. Please enter a positive number.");
                    }
                }

                selectedAccount.Deposit(amount);
            }
        }

         
        /// Handle withdrawal operation with input validation using while loop  
        private void WithdrawMoney()
        {
            Console.Clear();
            Thread.Sleep(200);
            Console.WriteLine("=== WITHDRAW MONEY ===");
            
            Account selectedAccount = SelectAccount();
            if (selectedAccount != null)
            {
                decimal amount = 0;
                bool validAmount = false;

                // While loop for input validation on withdraw amounts as required
                while (!validAmount)
                {
                    Console.Write("Enter withdrawal amount: $");
                    string input = Console.ReadLine();

                    if (decimal.TryParse(input, out amount) && amount > 0)
                    {
                        validAmount = true;
                    }
                    else
                    {
                        Console.WriteLine("Invalid amount. Please enter a positive number.");
                    }
                }

                selectedAccount.Withdraw(amount);
            }
        }

         
        /// Show all accounts using for loop as required        
        private void ShowAllAccounts()
        {
            Console.Clear();
            Thread.Sleep(200);
            Console.WriteLine("=== ALL ACCOUNTS ===");

            // For loop to show all accounts with their balances as required
            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {accounts[i].AccountNumber} - {accounts[i].Owner} - ${accounts[i].Balance:F2}");
            }

            Console.WriteLine($"\nTotal Accounts: {accounts.Count}");
            Console.WriteLine($"Total Balance Across All Accounts: ${accounts.Sum(a => a.Balance):F2}");
        }

         
        /// Demonstrate polymorphism using foreach loop as required
        /// Shows how different account types can be treated uniformly
        private void DemonstratePolymorphism()
        {
            Console.Clear();
            Thread.Sleep(200);
            Console.WriteLine("=== POLYMORPHISM DEMONSTRATION ===");
            Console.WriteLine("Displaying account types using polymorphism:");
            Console.WriteLine();

            // Foreach loop to display account types - demonstrates polymorphism
            foreach (Account account in accounts)
            {
                Console.Write($"Account {account.AccountNumber} ({account.Owner}): ");
                account.DisplayAccountType(); // Polymorphic call - different implementation for each subclass
            }

            Console.WriteLine();
            Console.WriteLine("This demonstrates polymorphism - the same method call");
            Console.WriteLine("produces different behavior based on the actual object type.");
        }

         
        /// Allow user to select an account by number
        private Account? SelectAccount()
        {
            // Checks if there are accounts present, user is notified if otherwise
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts available.");
                return null;
            }

            Console.WriteLine("Available Accounts:");
            
            // For loop for displaying accounts for selection
            for (int i = 0; i < accounts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {accounts[i].AccountNumber} - {accounts[i].Owner} (${accounts[i].Balance:F2})");
            }

            Console.Write("\nSelect account number (1-{0}): ", accounts.Count);
            string input = Console.ReadLine();

            if (int.TryParse(input, out int selection) && selection >= 1 && selection <= accounts.Count)
            {
                return accounts[selection - 1];
            }
            else
            {
                Console.WriteLine("Invalid selection.");
                return null;
            }
        }
    }
}