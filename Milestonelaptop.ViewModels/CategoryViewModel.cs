using System.ComponentModel.DataAnnotations;

namespace Milestonelaptop.ViewModels
{
    public class CategoryViewModel  : CreateCategoryViewModel
    {
        public int Id { get; set; }
    }

    public class CreateCategoryViewModel
    {
        [Required]
        [StringLength(maximumLength:50,  ErrorMessage = "Category Name is Too Long")]
        [Display(Name ="Category Name")]

        public string? Name { get; set; }
    }
}
 