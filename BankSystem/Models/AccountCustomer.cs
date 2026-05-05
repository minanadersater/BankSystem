namespace BankSystem.Models
{
    public class AccountCustomer
    {
        public int AccountId { get; set; }
        public Account Account { get; set; }

        public int CustomerId { get; set; }
        public Customer Customer { get; set; }

        public DateTime OwnershipStartDate { get; set; }
        public string OwnershipType { get; set; } // Primary / Co-holder
        public string AccountStatus { get; set; } // Active / Closed
    }
}