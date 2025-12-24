namespace MiniProject.Models
{
    public class Product:BaseEntity
    {
        public string Alt { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public string Image { get; set; }
        public string Name { get; set; }


        //Relational =>
        public Category Category { get; set; }
        public int CategoryId { get; set; }
    }
}
