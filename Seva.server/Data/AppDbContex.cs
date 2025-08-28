using Microsoft.EntityFrameworkCore;
using Seva.server.Models;
using System.ComponentModel.DataAnnotations;

namespace Seva.Server.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // DbSets
        public DbSet<Admin> Admins { get; set; }
        public DbSet<Availability> Availabilities { get; set; }
        public DbSet<Booking> Bookings { get; set; }
        public DbSet<Bookingrequestcs> BookingRequests { get; set; }
        public DbSet<Earning> Earnings { get; set; }
        public DbSet<Jobstatushistory> JobStatusHistories { get; set; }
        public DbSet<Notification> Notifications { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Provider_details> ProviderDetails { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<Service_category> ServiceCategories { get; set; }
        public DbSet<Services> Services { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<UserRoles> UserRoles { get; set; }
    }
}
