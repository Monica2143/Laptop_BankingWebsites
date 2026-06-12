namespace Milestonelaptop.ViewModels
{
    public class LaptopBrandViewModel: CreateLaptopBrandViewModel
    {
      
        public int Id { get; set; }
    }

    public class CreateLaptopBrandViewModel
    {
        public int LaptopId { get; set; }

        public int BrandId { get; set; }
    }
}