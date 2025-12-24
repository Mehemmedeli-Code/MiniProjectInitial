namespace MiniProject.ViewModels.Categories
{
    public class UpdateCategoryVM
    {
        public string Image { get; set; }
        public IFormFile? Photo { get; set; }
        public string Name { get; set; }
        public string Alternative { get; set; }
    }
}
