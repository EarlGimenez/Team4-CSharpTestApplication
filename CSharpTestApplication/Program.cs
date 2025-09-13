// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System;
namespace CSharpTestApplication
{
 
    /// Main program class - entry point for SimpleBankingSystem
    /// Demonstrates all fundamental C# concepts as requested
  
    class Program
    {
        
        /// Main entry point of the application
       
        static void Main(string[] args)
        {
            Console.WriteLine("Starting SimpleBankingSystem - Welcome Admin!");
            Console.WriteLine("This application demonstrates:");
            Console.WriteLine("- Abstraction (Abstract Account class)");
            Console.WriteLine("- Polymorphism (DisplayAccountType() method calls)");
            Console.WriteLine("- Encapsulation (Private fields with public properties)");
            Console.WriteLine("- All required loops (do-while, while, for, foreach)");
            Console.WriteLine("- Conditional statements (if-else, switch)");
            Console.WriteLine();
            
            Console.WriteLine("Press any key to start the banking system...");
            Console.ReadKey();

            // Create and run the banking system
            SimpleBankingSystem bankingSystem = new SimpleBankingSystem();
            bankingSystem.RunBankingSystem();
            
            Console.WriteLine("Program ended. Press any key to exit...");
            Console.ReadKey();
        }
    }
}