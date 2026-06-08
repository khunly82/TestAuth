namespace TestAuth.Entities
{
    public class User
    {
        public int Id { get; init; }
        public required string Email { get; set; }
        public required string Password { get; set; }
        public required string Role { get; set; }
    }
}
