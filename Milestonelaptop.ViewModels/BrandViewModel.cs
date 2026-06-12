using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace Milestonelaptop.ViewModels
{
    public class BrandViewModel : CreateBrandViewModel
    {
        public int Id { get; set; }
    }

    public class CreateBrandViewModel
    {
        [Required]
        [Display(Name = "Brand Name")]

        public string? Name { get; set; }

        public string? Image { get; set; }

        [Display(Name = "Brand Image")]

        public IFormFile? ImageFile { get; set; }
    }
}
