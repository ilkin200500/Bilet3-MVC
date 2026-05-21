using Bilet3.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet3.DAL
{
    public class ScenicDbContext : DbContext
    {
        public ScenicDbContext(DbContextOptions options) : base(options)
        {
        }

       public DbSet<Member> members {  get; set; }
    }
}
