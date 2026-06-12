using Microsoft.AspNetCore.Http;
using Milestonelaptop.Models;
using System.ComponentModel.DataAnnotations;

namespace Milestonelaptop.ViewModels
{
    public class UserViewModel : CreateUserViewModel
    {
        public string? Id { get; set; }
    }
    public class LoginViewModel
    {
      
        [Required(ErrorMessage = "Username is required")]
    [MinLength(4, ErrorMessage = "Username must be at least 4 characters long")]
        [Display(Name = "Username")]
        public string? UserName { get; set; }

   
        [Required]
        [DataType(DataType.Password)]
        [StringLength(15, ErrorMessage = "Your Password should be 8 characters")]

        public string? Password { get; set; }

    }
    public class CreateUserViewModel : LoginViewModel
    {
        [Required]
        public string? Name { get; set; }

        public string? Address { get; set; }

        [Required]
        [EmailAddress]

        public string? Email { get; set; }

        [Required(ErrorMessage = "Confirm Password is required")]
        [Display(Name = "Confirm Password")]
        [Compare("Password")]
        [DataType(DataType.Password)]


        public string? ConfirmPassword { get; set; }

        public Gender Gender { get; set; }

        public string? Image { get; set; }

        public IFormFile? ImageFile { get; set; }

        public string? Roles { get; set; }

        public IEnumerable<string>? RolesCollection { get; set; }
    }
}
