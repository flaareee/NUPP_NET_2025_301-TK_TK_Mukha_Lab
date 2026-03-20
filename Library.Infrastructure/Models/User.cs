using Microsoft.AspNetCore.Identity;

namespace Library.Infrastructure.Models
{
    public class User : IdentityUser 
    {
        public string FullName { get; set; } // Додаткова властивість [cite: 182]
    }
}