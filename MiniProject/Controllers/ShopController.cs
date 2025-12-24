using Microsoft.AspNetCore.Mvc;

namespace MiniProject.Controllers
{
    public class ShopController : Controller
    {
         private readonly AppDbContext _context;
        public ShopController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return BadRequest();
            }
            Product? product = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (product == null)
            {
                return NotFound();
            }
            List<Product> RelatedProduct = await _context.Products
                .Where(p => p.CategoryId == product.CategoryId && p.Id != id)
                .ToListAsync();
            DetailVM detailsVM = new()
            {
                Product = product,
                RelatedProduct = RelatedProduct,
            };
            return View(detailsVM);
        }
    }
}
