using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel.DataAnnotations;

namespace Milestonelaptop.ViewModels
{
    public class LaptopViewModel : CreateLaptopViewModel
    {
        public int Id { get; set; }
    }

    public class CreateLaptopViewModel
    {
        [Required]
        [StringLength(maximumLength: 50, ErrorMessage = "Laptop Model is too Long")]
        [Display(Name = "Laptop Model")]

        public string? Model { get; set; }

        [Required]
        [Display(Name = "Brand")]
        public int? BrandId { get; set; }


        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Manufacture Date")]

        public DateTime ManufactureDate { get; set; }

        [Range(1, 100)]

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]


        public float Price { get; set; }


        public string? Image { get; set; }

        [Display(Name = "Laptop Image")]

        public IFormFile? ImageFile { get; set; }

       //public string? Brands { get; set; }

        public string? Categories { get; set; }


        [Display(Name = "Categories")]
        public List<int>? CategorySelectedList { get; set; }


        [Display(Name = "Categories")]
        public MultiSelectList? ListOfCategories { get; set; }

        public BrandViewModel? Brand { get; set; }


    }



}
