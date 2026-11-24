namespace CodeCraft.DTO
{
    public class LoginResponseDTO
    {
        public string Token { get; set; }
        public DateTime Expiration { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }

        public string id { get; set; }
    }
}
