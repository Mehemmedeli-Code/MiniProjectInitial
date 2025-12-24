using MiniProject.Models;

namespace MiniProject.ViewModels.Categories
{
    public class GetCategoryVM
    {
        public string Name { get; set; }
        public string Alternative { get; set; }
        public string Img { get; set; }
        public int Id { get; set; }
        public List<Product>? Products { get; set; }
    }
}
