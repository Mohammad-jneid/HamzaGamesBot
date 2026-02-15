using Azure.Identity;

namespace HamzaGamesData
{
    public class UserDTO
    {
        public int UserId { get; set; }
        public long TelegramId { get; set; }
        public string Username { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string Password { get; set; }
        public decimal Balance { get; set; }  // Foreign key to Balance table
        public byte Role { get; set; }
    }

    // For registration
    public class UserCreateDTO
    { 
        public long TelegramId { get; set; }
        public string Username { get; set; } = null; 
    }

    // For updating profile
    public class UserUpdateDTO
    {
        public long TelegramId { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool Role { get; set; }
        public DateTime UpdatedAt { get; set; }
        public decimal? Balance { get; set; }
    }
}