using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using CheckoutApi.Infrastructure.Data;

namespace ServerLibrary.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<CheckoutDbContext>
    {
        public CheckoutDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CheckoutDbContext>();
            optionsBuilder.UseSqlServer("Server=(local);Database=CheckoutDb; Trusted_Connection=true;TrustServerCertificate =true;");

            return new CheckoutDbContext(optionsBuilder.Options);
        }
    }
}