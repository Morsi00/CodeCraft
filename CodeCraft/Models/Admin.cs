using Microsoft.AspNetCore.Identity;

namespace CodeCraft.Models
{

    // حسابات لوحة التحكم فقط
    public class ApplicationUser : IdentityUser
    {
        public string? FullName { get; set; }
        //public int Id { get; set; }
        //public string Username { get; set; } = null!;
        //public string Email { get; set; } = null!;
        //public string PasswordHash { get; set; } = null!;
        //public bool IsActive { get; set; } = true;
        //public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
