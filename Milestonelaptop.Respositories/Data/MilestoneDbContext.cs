using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Milestonelaptop.Models;
using System.Data;

namespace Milestonelaptop.Repositories.Data
{
    public class MilestoneDbContext: IdentityDbContext<ApplicationUser>
    {
        public MilestoneDbContext(DbContextOptions<MilestoneDbContext>options) :base(options) 
        {
            
        }
        public DbSet <Laptop> Laptops { get; set; }

        public DbSet<Brand> Brands { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<LaptopBrand> LaptopBrands { get; set; }

        public DbSet<LaptopCategory> LaptopCategories { get; set; }
        public DbSet<Order> Orders{ get; set; }
    }
}
