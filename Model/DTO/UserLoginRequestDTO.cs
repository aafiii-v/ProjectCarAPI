namespace ProjectCarAPI.Model.DTO
{
    public class UserLoginRequestDTO
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string UserName { get; set; }
        public string PasswordHash { get; set; }
        public string? SetToken { get; set; }
    }
}