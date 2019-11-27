using EFlow.Core.Extension;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EFlow.UI.Controllers
{
    public class HomeController : Controller
    {
        private readonly IHttpContextAccessor accessor;
        public HomeController(IHttpContextAccessor _accessor)
        {
            accessor = _accessor;
        }

        public IActionResult Index()
        {
            ViewBag.AuthMember = accessor.HttpContext.Session.GetAuth();

            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View();
        }

        public IActionResult Signup()
        {
            ViewBag.AuthMember = accessor.HttpContext.Session.GetAuth();

            if (TempData["ErrorMessage"] != null)
                ViewBag.ErrorMessage = TempData["ErrorMessage"];

            return View();
        }




        
    }
}