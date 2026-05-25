namespace BookingForm.Models
{
    public class City
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Reservation> Reservations { get; set; }

    }
}
