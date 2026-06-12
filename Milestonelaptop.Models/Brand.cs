using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace Milestonelaptop.Models
{
    public class Brand
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [DisplayName("Brand Name")]
        public string? Name { get; set; }

        public string? Image { get; set; }
    }
}
