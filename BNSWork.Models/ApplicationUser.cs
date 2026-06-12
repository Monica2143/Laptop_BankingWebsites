using Microsoft.AspNetCore.Identity;

namespace BNSWork.Models
{
    public class ApplicationUser: IdentityUser
    {
        public string? Name { get; set; }

        public string? Address { get; set; }

        public Gender Gender { get; set; }

        public string? Image { get; set; }


    }
}
