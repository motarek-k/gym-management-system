namespace GymManagementSystem.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Reception";
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; }
    }
}