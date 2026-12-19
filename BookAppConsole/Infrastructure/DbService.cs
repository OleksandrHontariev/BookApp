using DataLayer.EfCode;
using Microsoft.EntityFrameworkCore;

namespace BookAppConsole.Infrastructure
{
    public class DbService
    {
        private readonly string _connectionString;
        public EfCoreContext Context { get; }
        public DbService(string connectionString)
        {
            _connectionString = connectionString;
            Context = CreateDbContext();
        }

        private EfCoreContext CreateDbContext ()
        {
            var options = new DbContextOptionsBuilder<EfCoreContext>()
                .UseSqlServer(_connectionString)
                .LogTo(Console.WriteLine, Microsoft.Extensions.Logging.LogLevel.Information)
                .Options;

            return new EfCoreContext(options);
        }
    }
}
