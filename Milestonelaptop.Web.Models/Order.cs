using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milestonelaptop.Models
{
    public class Order
    {
        public int Id { get; set; }

        public Guid UserId { get; set; }

        public int LaptopId { get; set; }

        public DateTime TransactionDate  { get; set; }


        public string? ShippingAddress { get; set; }


        public string? CardNumber { get; set; }

        [NotMapped]

        public string? CardExpirationDate { get; set; }

        [NotMapped]

        public string? CardSecurityCode { get; set; }

        public int Quantity { get; set; }

        [DataType(DataType.Currency)]
        public double Total {  get; set; }



    }

}
