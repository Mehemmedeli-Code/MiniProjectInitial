namespace MiniProject.Models
{
    public class Category:BaseEntity
    {
        public string Name { get; set; }
        public string Image { get; set; }
        public string Alternative { get; set; }
        public List<Product>? Products { get; set; }
    }
}
