using lab_web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;

namespace lab_web.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApiProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ApiProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ApiProducts
        [HttpGet]
        [OutputCache(PolicyName = "ProductsList")]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts(int skip = 0, int limit = 10)
        {
            if (skip < 0 || limit < 1 || limit > 100 || skip > int.MaxValue - limit)
                return BadRequest("skip має бути невід’ємним, limit — від 1 до 100.");

            var items = await _context.Products
                .AsNoTracking()
                .OrderBy(p => p.Id)
                .Skip(skip)
                .Take(limit + 1)
                .ToListAsync();

            string? nextLink = null;

            if (items.Count > limit)
            {
                items.RemoveAt(limit);
                nextLink = Url.Action(nameof(GetProducts), new { skip = skip + limit, limit });
            }
            Response.Headers["X-Generated-At"] = DateTime.UtcNow.ToString("O");
            return Ok(new { items, skip, limit, nextLink });
        }

        // POST: api/ApiProducts
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            return product;
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (product.Id != 0 && product.Id != id)
                return BadRequest("ID у запиті та в URL мають збігатися.");

            var existing = await _context.Products.FindAsync(id);

            if (existing == null)
                return NotFound();

            existing.Title = product.Title;
            existing.ImageUrl = product.ImageUrl;
            existing.CategoryId = product.CategoryId;
            existing.ManufacturerId = product.ManufacturerId;

            await _context.SaveChangesAsync();

            return Ok(existing);
        }
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
                return NotFound();

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}
