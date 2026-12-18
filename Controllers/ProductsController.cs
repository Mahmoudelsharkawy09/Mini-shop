using Microsoft.AspNetCore.Mvc;
using Shop.Models;

namespace Shop.Controllers
{
    public class ProductsController : Controller
    {
        private static List<Product> products = new List<Product>
        {
            new Product
            {
                Id = 1,
                Name = "Wireless Mouse",
                Price = 10.99m,
                Category = "Electronics",
                Description = "A wireless mouse with a comfortable design."
            },

            new Product
            {
                Id = 2,
                Name = "Laptop Backpack",
                Price = 19.99m,
                Category = "Accessories",
                Description = "A durable backpack for carrying laptops."
            },

            new Product
            {
                Id = 3,
                Name = "USB-C Cable",
                Price = 5.99m,
                Category = "Electronics",
                Description = "A USB-C cable for charging and data transfer."
            },

            new Product
            {
                Id = 4,
                Name = "Developer Notebook",
                Price = 15.49m,
                Category = "Stationery",
                Description = "A notebook for programming notes."
            }
        };

        public IActionResult Index(string search, string category)
        {
            var filteredProducts = products.AsEnumerable();

            if (!string.IsNullOrEmpty(search))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p.Name.Contains(search,
                    StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(category))
            {
                filteredProducts = filteredProducts.Where(p =>
                    p.Category == category);
            }

            ViewBag.Categories = products
                .Select(p => p.Category)
                .Distinct()
                .ToList();

            ViewBag.Search = search;

            return View(filteredProducts.ToList());
        }

        public IActionResult Details(int id)
        {
            var product = products.FirstOrDefault(p => p.Id == id);

            if (product == null)
            {
                return NotFound();
            }

            return View(product);
        }
    }
}
