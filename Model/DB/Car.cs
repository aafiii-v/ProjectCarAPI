namespace ProjectCarAPI.Model.DB
{
    public class Car
    {
        public int Id { get; set; }
        public string Brand { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public int Year { get; set; }
        public decimal RentalPricePerDay { get; set; }
        public bool IsAvailable { get; set; }
        public string ImageUrl { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}