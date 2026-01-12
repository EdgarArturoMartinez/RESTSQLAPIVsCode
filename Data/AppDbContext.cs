using Microsoft.EntityFrameworkCore;
using RESTSQLAPIVsCode.Models;

namespace RESTSQLAPIVsCode.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<RESTSQLAPIVsCodeItem> RESTSQLAPIVsCodes { get; set; } = null!;
    }
}