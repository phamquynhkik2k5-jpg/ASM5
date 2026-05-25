using ASM5.Models;

namespace ASM5.ViewModels
{
    public class HomeIndexViewModel
    {
        public List<CategoryMenuItemViewModel> Categories { get; set; } = new();
        public List<Book> Books { get; set; } = new();
        public int? SelectedCategoryId { get; set; }
    }
}
