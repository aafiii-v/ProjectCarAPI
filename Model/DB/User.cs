namespace ProjectCarAPI.Model.DB
{
    public class User
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Salt { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; } = "User";
        public string SetToken { get; set; }

        public ICollection<Booking> Bookings { get; set; }
    }
}