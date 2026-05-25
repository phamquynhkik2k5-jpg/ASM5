using ASM5.Models;

namespace ASM5.ViewModels
{
    public class BookDetailsViewModel
    {
        public Book Book { get; set; } = new();
        public List<Book> RelatedBooks { get; set; } = new();
    }
}
