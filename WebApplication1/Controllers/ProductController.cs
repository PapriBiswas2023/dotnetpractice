using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class ProductController : Controller
    {
        dataLayer _dl;
        public ProductController(dataLayer dl)
        {
            _dl = dl;
        }
        public IActionResult Index()
        {
            var res = _dl.FetchAllProduct();
            return View(res);
        }
    }
}
