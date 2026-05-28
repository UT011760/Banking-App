using System;

namespace Banking_Application
{
    class BankAccount
    {
        // Properties
        public string AccountHolderName;
        public int AccountNumber;

        // private balance
        private double Balance;

        // Constructor
        public BankAccount(string name, int number, double balance)
        {
            AccountHolderName = name;
            AccountNumber = number;
            Balance = balance;
        }

        // Show Account Details
        public void ShowAccountDetails()
        {
            Console.WriteLine("==========================");
            Console.WriteLine("ACCOUNT DETAILS");
            Console.WriteLine("==========================");

            Console.WriteLine("Account Holder : " + AccountHolderName);
            Console.WriteLine("Account Number : " + AccountNumber);
            Console.WriteLine("Balance : " + Balance.ToString("F2"));

            Console.WriteLine("==========================");
        }

        // Check Balance
        public void CheckBalance()
        {
            Console.WriteLine("Current Balance : " + Balance.ToString("F2"));
        }

        // Deposit Method
        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance = Balance + amount;

                Console.WriteLine("Deposit Successful");
                Console.WriteLine("Updated Balance : " + Balance.ToString("F2"));
            }
            else
            {
                Console.WriteLine("Invalid Deposit Amount");
            }
        }

        // Withdraw Method
        public bool Withdraw(double amount)
        {
            if (amount > 0)
            {
                if (amount <= Balance)
                {
                    Balance = Balance - amount;

                    Console.WriteLine("Withdrawal Successful");
                    Console.WriteLine("Remaining Balance : " + Balance.ToString("F2"));

                    return true;
                }
                else
                {
                    Console.WriteLine("Insufficient Balance");
                    return false;
                }
            }
            else
            {
                Console.WriteLine("Invalid Withdrawal Amount");
                return false;
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            // Welcome Screen
            Console.WriteLine("==========================");
            Console.WriteLine("        LR BANK");
            Console.WriteLine("==========================");
            Console.WriteLine();

            // User Input
            Console.WriteLine("Enter Account Holder Name :");
            string name = Console.ReadLine();

            Console.WriteLine("Enter Account Number :");
            int number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter Opening Balance :");
            double balance = Convert.ToDouble(Console.ReadLine());

            // Object Create
            BankAccount account1 =
                new BankAccount(name, number, balance);

            // Loop
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("========== MENU ==========");
                Console.WriteLine("1. View Account");
                Console.WriteLine("2. Check Balance");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Exit");
                Console.WriteLine("==========================");

                Console.WriteLine("Choose An Option :");

                int choice =
                    Convert.ToInt32(Console.ReadLine());

                // View Account
                if (choice == 1)
                {
                    account1.ShowAccountDetails();
                }

                // Check Balance
                else if (choice == 2)
                {
                    account1.CheckBalance();
                }

                // Deposit
                else if (choice == 3)
                {
                    Console.WriteLine("Enter Deposit Amount :");

                    double depositAmount =
                        Convert.ToDouble(Console.ReadLine());

                    account1.Deposit(depositAmount);
                }

                // Withdraw
                else if (choice == 4)
                {
                    Console.WriteLine("Enter Withdrawal Amount :");

                    double withdrawAmount =
                        Convert.ToDouble(Console.ReadLine());

                    account1.Withdraw(withdrawAmount);
                }

                // Exit
                else if (choice == 5)
                {
                    Console.WriteLine("Thank You For Using LR BANK");
                    break;
                }

                // Invalid Option
                else
                {
                    Console.WriteLine("Invalid Menu Option");
                }

                Console.WriteLine();
                Console.WriteLine("Press Any Key To Continue");

                Console.ReadKey();

                Console.Clear();
            }
        }
    }
}