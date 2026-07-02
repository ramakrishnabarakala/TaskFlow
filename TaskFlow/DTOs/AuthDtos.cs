namespace TaskFlow.API.DTOs
{
    public class RegisterDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
        
    }

    public class LoginDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }

    public class CreateDeveloperDto
    {
        public string Username { get; set; }
        public string Password { get; set; }
    }
}