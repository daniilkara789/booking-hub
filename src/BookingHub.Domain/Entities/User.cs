using System;
using BookingHub.Domain.Enums;

namespace BookingHub.Domain.Entities
{
    public class User
    {
        public Guid Id { get; private set; }
        public string Email { get; private set; } = string.Empty;
        public string PasswordHash { get; private set; } = string.Empty;
        public string FullName { get; private set; } = string.Empty;
        public string? Phone { get; private set; }
        public UserRole Role { get; private set; }

        private User()
        {
        }

        public User(string email, string passwordHash, string fullName, string? phone, UserRole role)
        {
            Id = Guid.CreateVersion7();
            Email = NormalizeEmail(email);
            PasswordHash = passwordHash;
            FullName = fullName;
            Phone = phone;
            Role = role;
        }

        public static string NormalizeEmail(string email)
        {
            return email.Trim().ToLowerInvariant();
        }
    }
}
