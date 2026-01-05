using Microsoft.EntityFrameworkCore;
using ProjectDeneme.Models.Entities;

namespace ProjectDeneme.Data
{
    public static class CategoryData
    {
        public static void Seed(this ModelBuilder modelBuilder)
        {
            Category c1 = new()
            {
                ID = 1,
                CategoryName = "Elektronik Ürünler"
            };

            Category c2 = new()
            {
                ID = 2,
                CategoryName = "Ev Eşyaları"
            };


            modelBuilder.Entity<Category>().HasData(c1, c2);
        }
    }
}
