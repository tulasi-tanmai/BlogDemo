
using Microsoft.AspNetCore.Mvc;
using BlogDemo.Models;

namespace BlogDemo.Controllers

    {
        // Creating a class for the product controller
        public class ProductController : Controller
        {
            // Sample data for products
            private static readonly List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Slug = "laptop", Description = "High-performance laptop for all purposes.", Price = 75000, CreatedAt = DateTime.Now },
            new Product { Id = 2, Name = "Smartphone", Slug = "smartphone", Description = "Latest smartphone with amazing features.", Price = 45000, CreatedAt = DateTime.Now },
            new Product { Id = 3, Name = "Wireless Headphones", Slug = "wireless-headphones", Description = "Noise-cancelling wireless headphones.", Price = 12000, CreatedAt = DateTime.Now },
            new Product { Id = 4, Name = "Smartwatch", Slug = "smartwatch", Description = "Stylish smartwatch with health tracking.", Price = 9000, CreatedAt = DateTime.Now }
        };

            // Action method for product details based on slug
            [Route("product/{slug}")]
            public IActionResult Details(string slug)
            {
                var product = products.FirstOrDefault(p => p.Slug == slug);
                if (product == null)
                {
                    return NotFound();
                }
                return View(product);
            }

            // Optional: Action method to list all products
            [Route("products")]
            public IActionResult Index()
            {
                return View(products);
            }
        }
    }
    