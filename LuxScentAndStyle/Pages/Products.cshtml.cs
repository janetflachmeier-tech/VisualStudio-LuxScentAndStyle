using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LuxScentAndStyle.Pages
{
    public class ProductsModel : PageModel
    {
        public List<Product> Products { get; set; } = new()
        {
            // Perfumes
            new Product { Name = "Perfume Decant 10ml", Description = "Signature fragrance in 10ml bottle", Price = 25, Image = "perfume2.jpg" },
            new Product { Name = "Perfume Decant 20ml", Description = "Luxury fragrance in 20ml bottle", Price = 40, Image = "perfume4.jpg" },
            new Product { Name = "Perfume Decant 50ml", Description = "Premium fragrance in 50ml bottle", Price = 75, Image = "perfume5.jpg" },

            // Body Wash
            new Product { Name = "Body Wash Classic", Description = "Gentle cleansing with fragrance", Price = 12, Image = "bodywash.jpg" },
            new Product { Name = "Body Wash Wine", Description = "Luxury scented body wash", Price = 15, Image = "bodywash1.jpg" },
            new Product { Name = "Body Wash Deluxe", Description = "Premium body wash for elegance", Price = 18, Image = "bodywash2.jpg" },

            // Lotions
            new Product { Name = "Body Lotion 1", Description = "Moisturizing lotion with luxury scent", Price = 20, Image = "lotion2.jpg" },
            new Product { Name = "Body Lotion 2", Description = "Hydrating lotion for smooth skin", Price = 22, Image = "lotions.jpg" },
            new Product { Name = "Body Lotion 3", Description = "Premium lotion with fragrance", Price = 24, Image = "lotion3.jpg" },
            new Product { Name = "Body Lotion 5", Description = "Ultra-luxe hydrating body lotion", Price = 26, Image = "lotion5.jpg" },

            // Fragrance Mist
            new Product { Name = "Fragrance Mist 1", Description = "Light mist for everyday elegance", Price = 22, Image = "mist1.jpg" },
            new Product { Name = "Fragrance Mist 2", Description = "Refreshing mist with luxury scent", Price = 24, Image = "mist2.jpg" },
            new Product { Name = "Fragrance Mist 3", Description = "Premium mist for special occasions", Price = 26, Image = "mist3.jpg" },

            // Shampoo
            new Product { Name = "Shampoo Classic", Description = "Elegant fragrance shampoo", Price = 18, Image = "shampoo.jpg" },
            new Product { Name = "Shampoo Deluxe", Description = "Luxury shampoo for smooth hair", Price = 20, Image = "shampoo2.jpg" },

            // Soap
            new Product { Name = "Soap 1", Description = "Luxury soap bar", Price = 10, Image = "soap1.jpg" },
            new Product { Name = "Soap 3", Description = "Gentle cleansing soap", Price = 12, Image = "soap3.jpg" },
            new Product { Name = "Soap 4", Description = "Premium soap with fragrance", Price = 14, Image = "soap4.jpg" }
        };
    }

    public class Product
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
    }
}
