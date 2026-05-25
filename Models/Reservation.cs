using System.ComponentModel.DataAnnotations;

namespace BookingForm.Models
{
    public class Reservation
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public int CityId { get; set; }
        public City City { get; set; }
        public bool IsBoarding { get; set; }
        public bool IsFooding { get; set; }
        public bool IsSightseeing { get; set; }
        public int? CouponId { get; set; }
        public Coupon? Coupon { get; set; }
        public int Id { get; set; }

    }
}
