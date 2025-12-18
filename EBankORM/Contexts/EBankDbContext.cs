using EBankORM.Models;
using Microsoft.EntityFrameworkCore;

namespace EBankORM.Contexts
{
    public class EBankDbContext : DbContext
    {
        public DbSet<CreditType> CreditTypes { get; set; }
        public DbSet<Credit> Credits { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(ConnectionStrings.ConnectionString);
            base.OnConfiguring(optionsBuilder);
        }
    }
}
