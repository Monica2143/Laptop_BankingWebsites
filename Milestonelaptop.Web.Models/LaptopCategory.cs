using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Milestonelaptop.Models
{
    public class LaptopCategory
    {
        public int Id { get; set; }
        public int LaptopId { get; set; }

        public int  CategoryId { get; set; }
    }
}
