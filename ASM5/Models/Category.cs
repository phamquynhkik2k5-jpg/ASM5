using System.ComponentModel.DataAnnotations;

namespace ASM5.Models
{
    public class Category
    {
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Ten chu de khong duoc de trong.")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Ten chu de phai tu 2 den 100 ky tu.")]
        public string CategoryName { get; set; } = string.Empty;

        public List<Book> Books { get; set; } = new();
    }
}
