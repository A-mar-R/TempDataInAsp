using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using TempDataInAsp.Models;

namespace TempDataInAsp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["data"] = "Hello from ViewData!";
            ViewBag.data1 = "Hello from ViewBag!";
            TempData["data2"] = "Hello from TempData!";
            TempData.Keep();

            string[]arr = {"Amar", "Akbar", "Anthony" };
            TempData["data3"] = arr;
            TempData.Keep();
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
