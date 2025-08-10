using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using CartApi.Infrastructure.Data;

namespace CartApi.Infrastructure.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<CartDbContext>
    {
        public CartDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<CartDbContext>();
            optionsBuilder.UseSqlServer("Server=(local);Database=CartDb;Trusted_Connection=true;TrustServerCertificate=true;");
            return new CartDbContext(optionsBuilder.Options);
        }
    }
}