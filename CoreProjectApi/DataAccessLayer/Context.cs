using Microsoft.EntityFrameworkCore;

namespace CoreProjectApi.DataAccessLayer
{
    public class Context : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=BRAVEHEART404\\SQLEXPRESS;database=DbBlogApi;integrated security=true;");
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
