using Microsoft.AspNetCore.Mvc;
using System;

namespace MiniProject.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            HomeVM homeVM = new HomeVM()
            {
                Categories = await _context.Categories
                .OrderBy(c => c.CreatedAt)
                .Take(12)
                .ToListAsync(),
                Products = await _context.Products
                .OrderBy(p => p.CreatedAt)
                .Take(8)
                .ToListAsync(),
            };
            return View(homeVM);
        }
    }
}
