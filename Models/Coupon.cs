namespace BookingForm.Models
{
    public class Coupon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CraetedTime { get; set; }
        public DateTime ExpireDate { get; set; }
        public List<Reservation> Reservations { get; set; }

    }
}
