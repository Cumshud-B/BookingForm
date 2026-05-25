using BookingForm.Models;
using System.ComponentModel.DataAnnotations;

namespace BookingForm.ViewModels
{
    public class HomeVM
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [EmailAddress]
        public string Email { get; set; }
        public int CityId { get; set; }
        public bool IsBoarding { get; set; }
        public bool IsFooding { get; set; }
        public bool IsSightseeing { get; set; }
        public int? CouponId { get; set; }
        public List<City> Cities { get; set; } = new List<City>();
    }
}
