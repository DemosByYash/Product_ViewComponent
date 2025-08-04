using Microsoft.AspNetCore.Mvc;
using Products_ViewComponent.Models;

namespace Products_ViewComponent.Controllers
{
    public class HomeController : Controller
    {
        public static List<Products> AllProducts = new List<Products>
        {
            new Products(1, "Product 1", "Description for Product 1", 10, 19.99, true, 100, "/images/product1.jpg", "Electronics"),
            new Products(2, "Product 2", "Description for Product 2", 5, 29.99, false, 50, "/images/product2.jpg", "Books"),
            new Products(3, "Product 3", "Description for Product 3", 20, 9.99, true, 200, "/images/product3.jpg", "Clothes"),
            new Products(4, "Product 4", "Description for Product 4", 15, 39.99, false, 75, "/images/product4.jpg", "Electronics"),
            new Products(5, "Product 5", "Description for Product 5", 8, 49.99, true, 150, "/images/product5.jpg", "Electronics")
        };

        List <string> Categories = new List<string>
            {
                "Electronics",
                "Books",
                "Clothes"
            }; //Alternatively, a Set can be made to retrieve categories from products

    [Route("")]
        public IActionResult Index()
        {
            ViewBag.Categories = Categories;
            return View("Index", AllProducts);
        }

        [Route("{category}")]
        public IActionResult Category(string category)
        {
            if (Categories.Contains(category))
            {
                return ViewComponent("VCProducts", new { c1ategory = category });
            }
            else
            {
                return NotFound();
            }
        }


    }
}
