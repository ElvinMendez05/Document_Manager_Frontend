namespace Document_Manager_Frontend.Models.Dtos
{
    public class AuthResponse
    {
        public bool IsSuccess { get; set; }
        public string? Token { get; set; }
        public string? Message
        {
            get; set;
        }
    }
}
