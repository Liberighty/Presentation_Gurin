using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using Vegan_Cafe_FRIK_v_Tbilisi.Models;

namespace Vegan_Cafe_FRIK_v_Tbilisi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly CatalogSettings _settings;
        private readonly IWebHostEnvironment _environment;


        public HomeController(
            ILogger<HomeController> logger,
            CatalogSettings settings,
            IWebHostEnvironment environment)
        {
            _logger = logger;
            _settings = settings;
            _environment = environment;
        }

        public IActionResult Index()
        {
            ViewData["PageSize"] = _settings.PageSize;
            ViewData["Database"] = _settings.DatabaseName;
            ViewData["Environment"] = _environment.EnvironmentName;

            var products = GetMenuProducts();
            return View(products);
        }

        [HttpGet("/products")]
        public IActionResult Products()
        {
            var products = GetMenuProducts();
            return Json(products);
        }

        private string[] GetMenuProducts()
        {
            using var connection = new SqliteConnection(_settings.ConnectionString);
            connection.Open();

            using var command = connection.CreateCommand();
            command.CommandText = "SELECT Name FROM Products ORDER BY Id";

            var products = new List<string>();
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                products.Add(reader.GetString(0));
            }

            return products.Take(_settings.PageSize).ToArray();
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
