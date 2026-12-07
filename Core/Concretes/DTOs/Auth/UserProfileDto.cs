using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Concretes.DTOs.Auth
{
    public class UserProfileDto
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public string Role { get; set; } = null!;
        public DateTime? LastLoginAt { get; set; }
        public bool IsDeleted { get; set; }
    }
}
