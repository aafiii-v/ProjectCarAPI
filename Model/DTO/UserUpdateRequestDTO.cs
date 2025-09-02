namespace ProjectCarAPI.Model.DTO
{
    public class UserUpdateRequestDTO
    {
        public string Name { get; set; }
        public string UserName { get; set; }
        public string? PasswordHash { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
