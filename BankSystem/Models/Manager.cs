namespace BankSystem.Models
{
    public class Manager
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime HireDate { get; set; }

        // FK
        public int BranchId { get; set; }
        public Branch Branch { get; set; }
    }
}