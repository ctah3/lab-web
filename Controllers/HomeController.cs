using System.Diagnostics;
using lab_web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace lab_web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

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
        public IActionResult Statistics()
        {
            return View();
        }
        public IActionResult Notes()
        {
            return View();
        }
        [HttpGet("/api/stats/products-by-category")]
        public async Task<IActionResult> ProductsByCategory(
        [FromServices] AppDbContext db)
        {
            var statistics = await db.Categories
                .OrderBy(category => category.Name)
                .Select(category => new
                {
                    category = category.Name,
                    count = db.Products.Count(product => product.CategoryId == category.Id)
                })
                .ToListAsync();

            return Json(statistics);
        }
    }
}
