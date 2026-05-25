using BookingForm.Models;
using Microsoft.EntityFrameworkCore;

namespace BookingForm.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
      

        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<City> Cities { get; set; }
        public DbSet<Coupon> Coupons { get; set; }
    }
}
