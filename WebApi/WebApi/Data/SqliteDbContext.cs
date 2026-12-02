using Microsoft.EntityFrameworkCore;

namespace WebApi.Data
{
    public class SqliteDbContext : DbContext
    {
        public SqliteDbContext(DbContextOptions<SqliteDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
    }
}