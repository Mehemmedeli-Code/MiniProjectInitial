using MiniProject.Models;

namespace MiniProject.ViewModels
{
    public class DetailVM
    {
        public Product Product { get; set; }
        public List<Product> RelatedProduct { get; set; }
    }
}
