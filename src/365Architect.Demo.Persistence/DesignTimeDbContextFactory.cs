using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace _365Architect.Demo.Persistence
{
    public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
    {
        public ApplicationDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ApplicationDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=localhost\\SQLEXPRESS;Database=MenuNewsDb;Trusted_Connection=True;Encrypt=False;MultipleActiveResultSets=True;"
            );
            return new ApplicationDbContext(optionsBuilder.Options);
        }
    }
}
