using Microsoft.EntityFrameworkCore;
using ProjectCarAPI.Model.DB;

namespace ProjectCarAPI.Model
{
    public class ApplicationContext :DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> option) : base(option)
        {
            
        }

        public virtual DbSet<Car> Cars { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<Booking> Bookings { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder); // panggil default config EF Core
        }
    }
}
