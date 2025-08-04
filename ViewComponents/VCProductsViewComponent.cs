using Microsoft.AspNetCore.Mvc;
using Products_ViewComponent.Controllers;
using Products_ViewComponent.Models;

namespace Products_ViewComponent.ViewComponents
{
    public class VCProductsViewComponent:ViewComponent
    {
        public IViewComponentResult InvokeAsync(string c1ategory)
        {
            List<Products> filteredPro = (from Products p in HomeController.AllProducts
                                         where p.Category == c1ategory
                                         select p).ToList();
            return View(filteredPro);
        }
    }
}
