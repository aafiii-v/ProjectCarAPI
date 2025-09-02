namespace ProjectCarAPI.Model.DB
{
    public class Booking
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CarId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } // Booked, Completed, Cancelled

        // Relasi
        public User User { get; set; }
        public Car Car { get; set; }
    }
}
