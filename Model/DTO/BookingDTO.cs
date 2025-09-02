namespace ProjectCarAPI.Model.DTO
{
    public class BookingDTO
    {
        public string? Id { get; set; }
        public string? UserId { get; set; }
        public string? CarId { get; set; }
        public string? StartDate { get; set; }
        public string? EndDate { get; set; }
        public string? TotalPrice { get; set; }
        public string? Status { get; set; }

        public string? UserName { get; set; }

        public string? CarType { get; set; }
        public string? CarName { get; set; }
        public string? CarBrand { get; set; }
        public string? CarImageUrl { get; set; }
    }
}
