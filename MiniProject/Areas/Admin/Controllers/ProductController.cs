using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniProject.Data;
using MiniProject.Models;
using MiniProject.Utilities.Enums;
using MiniProject.Utilities.Extensions;
using MiniProject.ViewModels.Products;

namespace MiniProject.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _env;

        public ProductController(AppDbContext context, IWebHostEnvironment env)
        {

            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Index()
        {
            List<GetProductVM> productVMs = await _context.Products
                .Select(p => new GetProductVM
                {
                    Id = p.Id,
                    Description = p.Description,
                    CategoryName = p.Category.Name,
                    Name = p.Name,
                    Price = p.Price,
                    Image = p.Image,
                    Alternative = p.Alt,
                })
                .ToListAsync();
            return View(productVMs);
        }
        public async Task<IActionResult> Create()
        {
            CreateProductVM productVM = new CreateProductVM()
            {
                Categories = await _context.Categories.ToListAsync()
            };
            return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateProductVM productVM)
        {
            productVM.Categories = await _context.Categories.ToListAsync();
            if (!ModelState.IsValid)
            {
                return View(productVM);
            }
            if (productVM.Photo is null)
            {
                ModelState.AddModelError(nameof(CreateProductVM.Photo), "Image is required");
                return View(productVM);
            }
            if (!productVM.Photo.ValidateType("image/"))
            {
                ModelState.AddModelError(nameof(CreateProductVM.Photo), "File type is incorrect");
                return View(productVM);
            }
            if (!productVM.Photo.ValidateSize(FileSize.MB, 5))
            {
                ModelState.AddModelError(nameof(CreateProductVM.Photo), "File size is incorrect");
                return View(productVM);
            }
            bool result = productVM.Categories.Any(c => c.Id == productVM.CategoryId);
            if (!result)
            {
                ModelState.AddModelError(nameof(CreateProductVM.CategoryId), "Category does not exist.");
                return View(productVM);
            }
            bool resultName = await _context.Products.AnyAsync(p => p.Name == productVM.Name);
            if (resultName)
            {
                ModelState.AddModelError(nameof(CreateProductVM.Name), $"{productVM.Name} already exist.");
                return View(productVM);
            }
            string fileName = await productVM.Photo.CreateFileAsync(_env.WebRootPath, "admin", "images", "faces-clipart");
            Product product = new Product()
            {
                CreatedAt = DateTime.Now,
                Name = productVM.Name,
                Description = productVM.Description,
                Alt = productVM.Alternative,
                Price = productVM.Price.Value,
                Image = fileName,
                CategoryId = productVM.CategoryId.Value
            };
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Update(int? id)
        {
            if (id is null || id < 0)
            {
                return BadRequest();
            }
            Product? existed = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (existed is null)
            {
                return NotFound();
            }
            UpdateProductVM productVM = new UpdateProductVM()
            {
                Price = existed.Price,
                Description = existed.Description,
                Name = existed.Name,
                CategoryId = existed.CategoryId,
                Image = existed.Image,
                Categories = await _context.Categories.ToListAsync(),
                Alternative = existed.Alt,
            };
            return View(productVM);
        }
        [HttpPost]
        public async Task<IActionResult> Update(int? id, UpdateProductVM productVM)
        {
            Product? existed = await _context.Products
                .FirstOrDefaultAsync(p => p.Id == id);
            productVM.Categories = await _context.Categories.ToListAsync();
            if (!ModelState.IsValid)
            {
                return View(productVM);
            }
            if (productVM.Photo is not null)
            {
                if (!productVM.Photo.ValidateType("image/"))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.Photo), "File type is incorrrect");
                    return View(productVM);
                }
                if (!productVM.Photo.ValidateSize(FileSize.MB, 5))
                {
                    ModelState.AddModelError(nameof(UpdateProductVM.Photo), "File type is incorrrect");
                    return View(productVM);
                }
            }
            bool result = productVM.Categories.Any(c => c.Id == productVM.CategoryId);
            if (!result)
            {
                ModelState.AddModelError(nameof(UpdateProductVM.CategoryId), "Category does not exist.");
                return View(productVM);
            }
            if (productVM.Photo is not null)
            {
                string filename = await productVM.Photo.CreateFileAsync(_env.WebRootPath, "admin", "images", "faces-clipart");
                existed.Image.DeleteFile(_env.WebRootPath, "admin", "images", "faces-clipart");
                existed.Image = filename;
            }
            existed.Name = productVM.Name;
            existed.Price = productVM.Price.Value;
            existed.Description = productVM.Description;
            existed.Alt = productVM.Alternative;
            existed.CategoryId = productVM.CategoryId.Value;
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id is null || id < 1)
            {
                return BadRequest();
            }
            Product? exsited = await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
            if (exsited is null)
            {
                return NotFound();
            }
            exsited.Image.DeleteFile(_env.WebRootPath, "admin", "images", "faces-clipart");
            _context.Remove(exsited);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
        public async Task<IActionResult> Details(int? id)
        {
            if (id is null || id < 0)
            {
                return BadRequest();
            }
            Product? existed = await _context.Products
                .Include(p => p.Category)
                .FirstOrDefaultAsync(p => p.Id == id);
            if (existed is null)
            {
                return NotFound();
            }
            DetailsProductVM productVM = new DetailsProductVM()
            {
                Id = existed.Id,
                Alternative = existed.Alt,
                Name = existed.Name,
                Category = existed.Category,
                CategoryId = existed.CategoryId,
                Image = existed.Image,
                Description = existed.Description,
                Price = existed.Price,
            };
            return View(productVM);
        }
    }
}
