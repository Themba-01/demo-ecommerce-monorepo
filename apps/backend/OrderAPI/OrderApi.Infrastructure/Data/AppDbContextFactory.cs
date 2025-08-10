using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using OrderApi.Infrastructure.Data;

namespace ServerLibrary.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<OrderDbContext>
    {
        public OrderDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<OrderDbContext>();
            optionsBuilder.UseSqlServer("Server=(local);Database=OrderDb; Trusted_Connection=true;TrustServerCertificate =true;");

            return new OrderDbContext(optionsBuilder.Options);
        }
    }
}