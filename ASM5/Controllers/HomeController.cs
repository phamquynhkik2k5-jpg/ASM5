using System.Diagnostics;
using ASM5.Models;
using ASM5.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASM5.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? categoryId)
        {
            var categories = await _context.Categories
                .Select(c => new CategoryMenuItemViewModel
                {
                    CategoryId = c.CategoryId,
                    CategoryName = c.CategoryName,
                    BookCount = c.Books.Count
                })
                .OrderBy(c => c.CategoryName)
                .ToListAsync();

            var booksQuery = _context.Books
                .Include(b => b.Category)
                .AsQueryable();

            if (categoryId.HasValue)
            {
                booksQuery = booksQuery.Where(b => b.CategoryId == categoryId.Value);
            }

            var viewModel = new HomeIndexViewModel
            {
                Categories = categories,
                Books = await booksQuery.OrderBy(b => b.Title).ToListAsync(),
                SelectedCategoryId = categoryId
            };

            return View(viewModel);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
