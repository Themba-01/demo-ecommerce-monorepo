using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using ProductApi.Infrastructure.Data;

namespace ServerLibrary.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<ProductDbContext>
    {
        public ProductDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ProductDbContext>();
            optionsBuilder.UseSqlServer("Server=(local);Database=ECommerceDb; Trusted_Connection=true;TrustServerCertificate =true;");

            return new ProductDbContext(optionsBuilder.Options);
        }
    }
}