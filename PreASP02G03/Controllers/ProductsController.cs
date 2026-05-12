using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PreASP02G03.Models;

namespace PreASP02G03.Controllers
{
    public class ProductsController : Controller
    {
        //[Authorize(Roles = "Admin")]
        public IActionResult Index() //Get BaseUrl/Products/Index
        {

            List<Product> products = new List<Product>()
            {
                new Product(1, "Laptop"),
                new Product(2, "Phone"),
                new Product(3, "Iphone")
            };

            return View(products);
        }

    }
}
