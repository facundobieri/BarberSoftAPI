namespace Application.DTOs
{
    public class LoginResponse
    {
        public UserDto User { get; set; } = null!;

        public string Token { get; set; } = string.Empty;
    }
}
