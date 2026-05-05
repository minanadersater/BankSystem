using BankSystem.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace BankSystem
{
    public class BankDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("SERVER=(localdb)\\MSSQLLocalDB;Database=BankSystem;Trusted_Connection=true;trustServerCertificate=True");

        }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Manager> Managers { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<AccountCustomer> AccountCustomers { get; set; }

        //public BankDbContext(DbContextOptions<BankDbContext> options)
        //    : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // One-to-One Branch - Manager
            modelBuilder.Entity<Branch>()
                .HasOne(b => b.Manager)
                .WithOne(m => m.Branch)
                .HasForeignKey<Manager>(m => m.BranchId);

            // One-to-Many Branch - Accounts
            modelBuilder.Entity<Account>()
                .HasOne(a => a.Branch)
                .WithMany(b => b.Accounts)
                .HasForeignKey(a => a.BranchId);

            // Many-to-Many (Account - Customer)
            modelBuilder.Entity<AccountCustomer>()
                .HasKey(ac => new { ac.AccountId, ac.CustomerId });

            modelBuilder.Entity<AccountCustomer>()
                .HasOne(ac => ac.Account)
                .WithMany(a => a.AccountCustomers)
                .HasForeignKey(ac => ac.AccountId);

            modelBuilder.Entity<AccountCustomer>()
                .HasOne(ac => ac.Customer)
                .WithMany(c => c.AccountCustomers)
                .HasForeignKey(ac => ac.CustomerId);

            // Account - Transactions
            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId);

            // Unique Constraints
            modelBuilder.Entity<Branch>()
                .HasIndex(b => b.Code)
                .IsUnique();

            modelBuilder.Entity<Account>()
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            //  Seeding
            modelBuilder.Entity<Branch>().HasData(
                new Branch
                {
                    Id = 1,
                    Name = "Main Branch",
                    Code = "BR001",
                    Address = "Cairo",
                    PhoneNumber = "01000000000"
                },
                new Branch
                {
                    Id = 2,
                    Name = "Alex Branch",
                    Code = "BR002",
                    Address = "Alexandria",
                    PhoneNumber = "01111111111"
                }
            );

            modelBuilder.Entity<Manager>().HasData(
                new Manager
                {
                    Id = 1,
                    FullName = "Ahmed Ali",
                    Email = "ahmed@bank.com",
                    PhoneNumber = "01222222222",
                    HireDate = new DateTime(2020, 1, 1),
                    BranchId = 1
                },
                new Manager
                {
                    Id = 2,
                    FullName = "Sara Mohamed",
                    Email = "sara@bank.com",
                    PhoneNumber = "01555555555",
                    HireDate = new DateTime(2021, 5, 1),
                    BranchId = 2
                }
            );
        }

    }
}
