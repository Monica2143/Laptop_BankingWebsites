using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Milestonelaptop.Models
{
    public class Laptop
    {
        public int Id { get; set; }

        [Required]
        public required string BrandId { get; set; }

        [ForeignKey("BrandId")]
        public virtual required Brand Brand { get; set; }

        [Required]
        public required string Model { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayName("Manufacture Date")]
        public DateTime ManufactureDate { get; set; }

        [Required]
        [Range (0, 100)]
        public int Quantity { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public float Price { get; set; }

        [Required]
        public required string Image  { get; set; }

        [NotMapped]
        public virtual IEnumerable<Category>? Categories { get; set; }

        [NotMapped]
        public virtual IEnumerable<Brand>?Ports { get; set; }
    }
}
