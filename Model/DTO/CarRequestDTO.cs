namespace ProjectCarAPI.Model.DTO
{
    public class CarRequestDTO
    {
        public string Brand { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string? Year { get; set; }
        public string RentalPricePerDay { get; set; }
        public string? ImageUrl { get; set; }
    }
}