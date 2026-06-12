namespace Milestonelaptop.ViewModels
{
    public class LaptopCategoryViewModel : CreateLaptopCategoryViewModel
    {
        public int Id { get; set; }
    }

    public class CreateLaptopCategoryViewModel
    {
        public int LaptopId { get; set; }

        public int CategoryId { get; set; }
    }
}
