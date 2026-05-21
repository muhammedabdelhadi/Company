using System.Diagnostics;
using Company.Models;
using Microsoft.AspNetCore.Mvc;

namespace Company.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public string Welcome()
        {
            return "Welcome MVC";
        }

        public ContentResult ShowMsg()
        {
            ContentResult result = new ContentResult();
            result.Content = "Hello Form Controller To View";
            return result;
            

        }

        public ViewResult ShowView()
        {
            ViewResult result = new ViewResult();
            result.ViewName = "View1";
            return result ;
        }

        public IActionResult ShowMix(int no,string name,int id)
        {
            if (no != 13)
            {
                //ViewResult result = new ViewResult();
                //result.ViewName = "View1";
                //return result;
                 return View("View1");
            }

            else
            {
                //ContentResult result = new ContentResult();
                //result.Content = "Hello Form Controller To View";
                //return result;
                return Content("Hello Form Controller To View");

            }
        }

        //public ViewResult View(String viewName)
        //{
        //    ViewResult result = new ViewResult();
        //    result.ViewName = viewName;
        //    return result;

        //}
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
