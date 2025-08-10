using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using AuthenticationApi.Infrastructure.Data;

namespace ServerLibrary.Data
{
    public class AppDbContextFactory : IDesignTimeDbContextFactory<AuthenticationDbContext>
    {
        public AuthenticationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<AuthenticationDbContext>();
            optionsBuilder.UseSqlServer("Server=(local);Database=ECommerceDb; Trusted_Connection=true;TrustServerCertificate =true;");

            return new AuthenticationDbContext(optionsBuilder.Options);
        }
    }
}