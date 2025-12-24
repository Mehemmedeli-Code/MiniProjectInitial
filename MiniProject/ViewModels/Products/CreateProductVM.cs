using MiniProject.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniProject.ViewModels.Products
{
    public class CreateProductVM
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public IFormFile Photo { get; set; }
        public string Alternative { get; set; }
        [Required]
        public decimal? Price { get; set; }
        //Relational
        public List<Category>? Categories { get; set; }
        [Required]
        public int? CategoryId { get; set; }

    }
}
