using BNSWork.Models;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace BNSWork.ViewModels
{

    public class LoginViewModel
    {

        [DataType(DataType.EmailAddress)]
        public string? Email { get; set; }

        [Required(ErrorMessage = "Username is required")]
        [MinLength(4, ErrorMessage = "Username must be at least 4 characters long")]
        [Display(Name = "Username")]
        public string? UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [StringLength(15, ErrorMessage = "Your Password should be 8 characters")]
        public string? Password { get; set; }

    }
    public class UserViewModel : LoginViewModel
    {
        public string? Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public Gender Gender { get; set; }
        public string? Image { get; set; }
        public IFormFile? ImageFile { get; set; }

        [Required]
        [Compare("Password")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm Password")]

        public string? ConfirmPassword { get; set; }
        public ICollection<string>? Roles { get; set; }
        public string? SelectedRoles { get; set; }


    }
}
