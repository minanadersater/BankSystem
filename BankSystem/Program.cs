using BankSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BankSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using BankDbContext context = new BankDbContext();

            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("        National Bank - Management");
                Console.WriteLine("========================================");
                Console.WriteLine("1) Add a new Customer");
                Console.WriteLine("2) Open a new Account for a Customer");
                Console.WriteLine("3) Update Account Status (Active / Closed)");
                Console.WriteLine("4) Remove an Account from a Customer");
                Console.WriteLine("5) List all Customers (with accounts)");
                Console.WriteLine("0) Exit");
                Console.WriteLine("----------------------------------------");

                Console.Write("Enter choice: ");
                var choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            AddCustomer(context);
                            break;
                        case "2":
                            OpenAccount(context);
                            break;
                        case "3":
                            UpdateAccountStatus(context);
                            break;
                        case "4":
                            RemoveAccount(context);
                            break;
                        case "5":
                            ListCustomers(context);
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine(" Invalid choice!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($" Error: {ex.Message}");
                }

                Pause();
            }
        }

        // Add Customer
        static void AddCustomer(BankDbContext context)
        {
            Console.WriteLine("--- Add New Customer ---");

            Console.Write("Full Name     : ");
            var name = Console.ReadLine();

            Console.Write("National ID   : ");
            var nid = Console.ReadLine();

            var dob = ReadDate("Date of Birth : (yyyy-MM-dd) ");

            Console.Write("Email         : ");
            var email = Console.ReadLine();

            Console.Write("Phone         : ");
            var phone = Console.ReadLine();

            Console.Write("Address       : ");
            var address = Console.ReadLine();

            Console.WriteLine("Customer Type:");
            Console.WriteLine("    1) Individual");
            Console.WriteLine("    2) Business");

            int typeChoice = ReadInt("Choice: ");

            if (typeChoice != 1 && typeChoice != 2)
            {
                Console.WriteLine(" Invalid choice!");
                return;
            }

            string type = typeChoice == 1 ? "Individual" : "Business";

            var customer = new Customer
            {
                FullName = name,
                NationalId = nid,
                DateOfBirth = dob,
                Email = email,
                PhoneNumber = phone,
                Address = address,
                CustomerType = type
            };

            context.Customers.Add(customer);
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nCustomer created successfully. CustomerId = {customer.Id}");
            Console.ResetColor();
        }

        // Open Account
        
        static void OpenAccount(BankDbContext context)
        {
            Console.WriteLine("--- Open New Account ---");

            Console.Write("Account Number : ");
            var accNum = Console.ReadLine();

            if (context.Accounts.Any(a => a.AccountNumber == accNum))
            {
                Console.WriteLine(" Account number already exists!");
                return;
            }

            Console.WriteLine("Account Type:");
            Console.WriteLine("    1) Savings");
            Console.WriteLine("    2) Current");
            Console.WriteLine("    3) Business");

            int typeChoice = ReadInt("Choice: ");

            if (typeChoice < 1 || typeChoice > 3)
            {
                Console.WriteLine(" Invalid choice!");
                return;
            }

            string accType = typeChoice switch
            {
                1 => "Savings",
                2 => "Current",
                3 => "Business"
            };

            Console.Write("Branch Code : ");
            var branchCode = Console.ReadLine();

            int custId = ReadInt("Customer Id : ");

            Console.WriteLine("Ownership Role:");
            Console.WriteLine("    1) Primary");
            Console.WriteLine("    2) CoHolder");

            int roleChoice = ReadInt("Choice: ");

            if (roleChoice != 1 && roleChoice != 2)
            {
                Console.WriteLine(" Invalid choice!");
                return;
            }

            string role = roleChoice == 1 ? "Primary" : "CoHolder";

            Console.WriteLine($"\nValidating branch '{branchCode}' and customer #{custId}...");

            var branch = context.Branches.FirstOrDefault(b => b.Code == branchCode);
            var customer = context.Customers.Find(custId);

            if (branch == null || customer == null)
            {
                Console.WriteLine(" Branch or Customer not found!");
                return;
            }

            var account = new Account
            {
                AccountNumber = accNum,
                AccountType = accType,
                OpeningDate = DateTime.Now,
                CurrentBalance = 0,
                BranchId = branch.Id
            };

            context.Accounts.Add(account);
            context.SaveChanges();

            context.AccountCustomers.Add(new AccountCustomer
            {
                AccountId = account.Id,
                CustomerId = custId,
                OwnershipStartDate = DateTime.Now,
                OwnershipType = role,
                AccountStatus = "Active"
            });

            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"Account '{accNum}' created and linked to customer {custId} as {role} owner.");
            Console.ResetColor();
        }

        
        // Update Account Status
        
        static void UpdateAccountStatus(BankDbContext context)
        {
            Console.WriteLine("--- Update Account Status ---");

            Console.Write("Account Number : ");
            var accNum = Console.ReadLine();

            int custId = ReadInt("Customer Id    : ");

            Console.WriteLine("New Status:");
            Console.WriteLine("    1) Active");
            Console.WriteLine("    2) Closed");

            int choice = ReadInt("Choice: ");

            if (choice != 1 && choice != 2)
            {
                Console.WriteLine(" Invalid choice!");
                return;
            }

            string newStatus = choice == 1 ? "Active" : "Closed";

            var relation = context.AccountCustomers
                .Include(x => x.Account)
                .FirstOrDefault(x => x.Account.AccountNumber == accNum && x.CustomerId == custId);

            if (relation == null)
            {
                Console.WriteLine(" Not found!");
                return;
            }

            relation.AccountStatus = newStatus;
            context.SaveChanges();

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\nStatus updated to {newStatus}.");
            Console.ResetColor();
        }

       
        // Remove Account
        
        static void RemoveAccount(BankDbContext context)
        {
            Console.WriteLine("--- Remove Account From Customer ---");

            Console.Write("Account Number : ");
            var accNum = Console.ReadLine();

            int custId = ReadInt("Customer Id    : ");

            var relation = context.AccountCustomers
                .Include(x => x.Account)
                .FirstOrDefault(x => x.Account.AccountNumber == accNum && x.CustomerId == custId);

            if (relation == null)
            {
                Console.WriteLine(" Not found!");
                return;
            }

            var account = relation.Account;

            context.AccountCustomers.Remove(relation);
            context.SaveChanges();

            Console.WriteLine("\nOwnership link deleted.");

            if (!context.AccountCustomers.Any(x => x.AccountId == account.Id))
            {
                context.Accounts.Remove(account);
                context.SaveChanges();

                Console.WriteLine($"That was the last owner - account '{accNum}' was also removed.");
            }
        }

        
        // List Customers
        
        static void ListCustomers(BankDbContext context)
        {
            Console.WriteLine("--- All Customers ---");

            var customers = context.Customers
                .Include(c => c.AccountCustomers)
                .ThenInclude(ac => ac.Account)
                .ThenInclude(a => a.Branch)
                .ToList();

            foreach (var c in customers)
            {
                Console.WriteLine($"#{c.Id} {c.FullName} ({c.CustomerType})");

                if (!c.AccountCustomers.Any())
                {
                    Console.WriteLine("   (no accounts)\n");
                    continue;
                }

                foreach (var ac in c.AccountCustomers)
                {
                    var acc = ac.Account;

                    Console.WriteLine(
                        $"   {acc.AccountNumber}  {acc.AccountType}  Balance: {acc.CurrentBalance:N2}  {ac.OwnershipType}  {ac.AccountStatus}  @ {acc.Branch.Name}"
                    );
                }

                Console.WriteLine();
            }
        }

        
        // Helpers
        
        static int ReadInt(string message)
        {
            int value;
            while (true)
            {
                Console.Write(message);
                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine(" Invalid input! Please enter a valid number.");
            }
        }

        static DateTime ReadDate(string message)
        {
            DateTime value;
            while (true)
            {
                Console.Write(message);
                var input = Console.ReadLine();

                if (DateTime.TryParseExact(input, "yyyy-MM-dd", null,
                    System.Globalization.DateTimeStyles.None, out value))
                    return value;

                Console.WriteLine(" Invalid date! Use format yyyy-MM-dd (e.g., 2000-01-25)");
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nPress any key to return to the menu...");
            Console.ReadKey();
        }
    }
}