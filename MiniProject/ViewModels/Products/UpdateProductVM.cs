using MiniProject.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniProject.ViewModels.Products
{
    public class UpdateProductVM
    {
        public string Name { get; set; }
        [Required]
        public decimal? Price { get; set; }
        public string Image { get; set; }
        public IFormFile? Photo { get; set; }
        public string Description { get; set; }
        public string Alternative { get; set; }
        //Relational
        public List<Category>? Categories { get; set; }
        [Required]
        public int? CategoryId { get; set; }
    }
}
