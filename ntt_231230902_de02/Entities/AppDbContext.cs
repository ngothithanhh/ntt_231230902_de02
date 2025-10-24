using Microsoft.EntityFrameworkCore;

namespace ntt_231230902_de02.Entities
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
