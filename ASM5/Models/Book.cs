using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace ASM5.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ten sach khong duoc de trong.")]
        [StringLength(200, MinimumLength = 2, ErrorMessage = "Ten sach phai tu 2 den 200 ky tu.")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Tac gia khong duoc de trong.")]
        [StringLength(120, MinimumLength = 2, ErrorMessage = "Tac gia phai tu 2 den 120 ky tu.")]
        public string Author { get; set; } = string.Empty;

        [Precision(18, 2)]
        [Range(1000, 1000000000, ErrorMessage = "Gia sach phai lon hon 1.000 VND.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Mo ta khong duoc de trong.")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Mo ta phai tu 10 den 2000 ky tu.")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Thong tin anh khong duoc de trong.")]
        [StringLength(1000, ErrorMessage = "Du lieu anh qua dai.")]
        [RegularExpression(@"^(https?:\/\/.+|[^\\/:*?""<>|]+\.(jpg|jpeg|png|webp))$", ErrorMessage = "Anh phai la URL http(s) hop le hoac ten file .jpg, .jpeg, .png, .webp.")]
        public string Image { get; set; } = string.Empty;

        [Range(1, int.MaxValue, ErrorMessage = "Ban phai chon chu de.")]
        public int CategoryId { get; set; }

        public Category? Category { get; set; }
    }
}
