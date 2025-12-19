using Microsoft.EntityFrameworkCore;
using Reservation.Models;

namespace Reservation.Context
{
    public class ReservationDbContext:DbContext
    {

        public DbSet<TourPackages> TourPackages { get; set; }
        public DbSet<DiscountCoupon> DiscountCoupons { get; set; }

        public DbSet<Customer> Customers { get; set; }

        public DbSet <UserReservation> Reservations { get; set; }
        public ReservationDbContext(DbContextOptions<ReservationDbContext> options):base(options)
        {
            
        }

    }
}
