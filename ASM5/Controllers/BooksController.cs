using ASM5.Models;
using ASM5.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ASM5.Controllers
{
    public class BooksController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public BooksController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<IActionResult> Index()
        {
            var books = await _context.Books
                .Include(b => b.Category)
                .OrderBy(b => b.Title)
                .ToListAsync();

            return View(books);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            var viewModel = new BookDetailsViewModel
            {
                Book = book,
                RelatedBooks = await _context.Books
                    .Include(b => b.Category)
                    .Where(b => b.CategoryId == book.CategoryId && b.Id != book.Id)
                    .OrderBy(b => b.Title)
                    .Take(4)
                    .ToListAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> Create()
        {
            await LoadCategoriesAsync();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Book book)
        {
            await ValidateBookAsync(book);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(book.CategoryId);
                return View(book);
            }

            book.Image = NormalizeImageValue(book.Image);
            _context.Books.Add(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books.FindAsync(id);
            if (book == null)
            {
                return NotFound();
            }

            await LoadCategoriesAsync(book.CategoryId);
            return View(book);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return NotFound();
            }

            await ValidateBookAsync(book);

            if (!ModelState.IsValid)
            {
                await LoadCategoriesAsync(book.CategoryId);
                return View(book);
            }

            book.Image = NormalizeImageValue(book.Image);
            _context.Books.Update(book);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var book = await _context.Books
                .Include(b => b.Category)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var book = await _context.Books.FindAsync(id);
            if (book != null)
            {
                _context.Books.Remove(book);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task LoadCategoriesAsync(int? selectedCategoryId = null)
        {
            ViewBag.CategoryId = new SelectList(
                await _context.Categories.OrderBy(c => c.CategoryName).ToListAsync(),
                nameof(Category.CategoryId),
                nameof(Category.CategoryName),
                selectedCategoryId);
        }

        private async Task ValidateBookAsync(Book book)
        {
            book.Image = NormalizeImageValue(book.Image);

            var categoryExists = await _context.Categories.AnyAsync(c => c.CategoryId == book.CategoryId);
            if (!categoryExists)
            {
                ModelState.AddModelError(nameof(Book.CategoryId), "Chu de duoc chon khong hop le.");
            }

            if (!IsExternalImageUrl(book.Image))
            {
                var imagePath = Path.Combine(_environment.WebRootPath, "Content", "ImageBooks", book.Image);
                if (!System.IO.File.Exists(imagePath))
                {
                    ModelState.AddModelError(nameof(Book.Image), "Neu khong dung URL thi anh phai ton tai trong wwwroot/Content/ImageBooks.");
                }
            }
        }

        private static string NormalizeImageValue(string image)
        {
            var value = image?.Trim() ?? string.Empty;
            return IsExternalImageUrl(value) ? value : Path.GetFileName(value);
        }

        private static bool IsExternalImageUrl(string image)
        {
            return Uri.TryCreate(image, UriKind.Absolute, out var uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps);
        }
    }
}
