using Reservation.Context;
using Reservation.Models;

namespace Reservation.Services
{
    public class CRUDService // Create Delete, Update, GetById, Getall
    {
        ReservationDbContext _context;
        public CRUDService(ReservationDbContext context)
        {
            _context = context; 
        }

        public string CreateTourPackage(string cityname)
        {

            var package = new TourPackages
            {
                CityName = cityname
            };

            _context.Add(package);
            var count=_context.SaveChanges();
            if (count == 0) return "Adding failed";
            return "Added successfully";
        }

        public TourPackages  GetTourPackages(int id)
        {
            var package= _context.TourPackages.FirstOrDefault(t=>t.Id==id);
            if(package is null)
            {
                throw new Exception("Package not found");
            }
            return package;

        }
        public DiscountCoupon GetDiscountByName(string coupon)
        {
            var discount= _context.DiscountCoupons.FirstOrDefault(d => d.Coupon == coupon);
            if (discount is null)
            {
                throw new Exception("coupon not found");
            }
            return discount;

        }


    }
}
