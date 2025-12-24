using MiniProject.Models;

namespace MiniProject.ViewModels.Products
{
    public class DetailsProductVM
    {
        public decimal Price { get; set; }
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; }
        public string Alternative { get; set; }
        public string Description { get; set; }

        //Relational =>
        public Category Category { get; set; }
        public int CategoryId { get; set; }
    }
}
