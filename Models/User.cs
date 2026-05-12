using System;

namespace WordProject.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public User() { }

        public User(string username, string password)
        {
            Username = username;
            Password = password;
            CreatedAt = DateTime.UtcNow;
        }
    }
}