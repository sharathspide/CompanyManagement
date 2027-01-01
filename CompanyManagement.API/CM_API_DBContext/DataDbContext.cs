using CompanyManagement.API.DataModels;
using Microsoft.EntityFrameworkCore;

namespace CompanyManagement.API.CM_API_DBContext
{
    public class DataDbContext:DbContext
    {
        public DataDbContext(DbContextOptions<DataDbContext> options) : base(options)
        {
        }
        public DbSet<Company> Companies { get; set; }
    }
}
