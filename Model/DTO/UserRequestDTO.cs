namespace ProjectCarAPI.Model.DTO
{
    public class UserRequestDTO
    {
        public string Name { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Role { get; set; } = "User";
        public string? SetToken { get; set; }
    }
}