using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Milestonelaptop.ViewModels
{
    public class OrderViewModel : CreateOrderViewModel
    {
        public int Id { get; set; }

    }
    public class CreateOrderViewModel
    {
        public Guid UserId { get; set; }

        public int LaptopId { get; set; }

        [DataType(DataType.DateTime)]

        public DateTime TransactionDate { get; set; }

        public string? ShippingAddress { get; set; }

        public string? CardNumber { get; set; }

        public string? CardExpirationDate { get; set; }

        public string? CardSecurityCode { get; set; }

        [Range(1, 5)]

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]

        public float Total { get; set; }

        [NotMapped]

        public LaptopViewModel? Laptop { get; set; }
    }
}