using System.Diagnostics;
using azureCloudTraining2.Models;
using Microsoft.AspNetCore.Mvc;

namespace azureCloudTraining2.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private static List<Employee> _employee = new List<Employee>()
        {
            new Employee(){Id=1, Name="Jon", City="Pune"},
            new Employee(){Id=2, Name="Don", City="Mumbai"},
            new Employee(){Id=3, Name="Mon", City="Delhi"},
            new Employee(){Id=4, Name="Gone", City="Banglore"}
        };

        /// <summary>
        /// action to show employee in lists
        /// </summary>
        /// <param name="logger"></param>
        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var emp = _employee.ToList();
            return View(emp);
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
