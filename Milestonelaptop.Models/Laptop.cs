using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Milestonelaptop.Models
{
    public class Laptop
    {
        public int Id { get; set; }


        [ForeignKey(nameof(Brand))]
        public int BrandId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [DisplayName("Model Name")]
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
        public string? Image  { get; set; }
       
        [NotMapped]
        public virtual Brand? Brand { get; set; }

        [NotMapped]
        public virtual IEnumerable<Category>? Categories { get; set; }


    }
}
