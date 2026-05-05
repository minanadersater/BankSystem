using System.Transactions;

namespace BankSystem.Models
{
    public class Account
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal CurrentBalance { get; set; }
        public string AccountType { get; set; }
        public DateTime OpeningDate { get; set; }

        // FK
        public int BranchId { get; set; }
        public Branch Branch { get; set; }

        public ICollection<AccountCustomer> AccountCustomers { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}