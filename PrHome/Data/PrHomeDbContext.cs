using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using PrHome.Models;
using Object = PrHome.Models.Object;

namespace PrHome.Data
{
    public class PrHomeDbContext: IdentityDbContext 
    {
        public PrHomeDbContext(DbContextOptions<PrHomeDbContext> options)
            : base(options)
        {
        }


        public DbSet<Expenses> Expenses { get; set; }
        public DbSet<Object> Object { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<ExpensesCategory> ExpensesCategory { get; set; }
        public DbSet<Invoice> Invoices { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Chip> Chip { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Product> Product { get; set; }
        public DbSet<Status> Status { get; set; }
        public DbSet<PaymentPlan> PaymentPlan { get; set; }
        public DbSet<Users> Users { get; set; }
    }
}
