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

        public IActionResult Index(string? searchString)
        {
            var res = _dl.FetchAll();
            if (!String.IsNullOrEmpty(searchString)) 
            { 
                res=_dl.SearchAll(searchString);
                ViewBag.SearchString = searchString;

            }
            return View(res);
        }
        public IActionResult Del(int id)
        {
            bool success=_dl.Delete(id);
            if (success)
            {
                TempData["Sms"] = "Delete Successfully Completed";
            }
            else
            {
                TempData["Sms"] = "Delete Failed";
            }
            return RedirectToAction("Index");
        }

        public IActionResult EmpDetails(int id) { 
            var res=_dl.GetDetail(id);
            return View(res);
        }
        [HttpGet]
        public IActionResult Create()
        {
           // var res = _dl.Create();
            return View();
        }
        [HttpPost]
        public IActionResult Create(emp obj)
        {
            try
            {
                bool ok=_dl.Create(obj);
                if (ok)
                {
                    TempData["Sms"] = "Insert Successful";
                }
                else
                {
                    TempData["Sms"] = "Insert Failed";
                }

            }
            catch (Exception ex) { }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {

            var res = _dl.GetDetail(id);
            return View(res);

        }
        [HttpPost]
        public IActionResult Edit(emp obj)
        {
            try
            {
                if (obj.hire_date == null)
                {
                    obj.hire_date = DateTime.Now;
                }
                bool update=_dl.Update(obj);
                if(update)
                {
                    TempData["Sms"] = "Update Successful";
                }
                else
                {
                    TempData["Sms"] = "Update Failed";
                }

            }
            catch (Exception ex) { throw; }
            return RedirectToAction("Index");
        }
    }
}
