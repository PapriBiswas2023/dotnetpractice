using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class empController : Controller
    {

        dataLayer _dl;
        public empController(dataLayer dl)
        {
            _dl = dl;
        }

        public IActionResult Index()
        {
            var res = _dl.FetchAll();
            return View(res);
        }
    }
}
