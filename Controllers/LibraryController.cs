using Microsoft.AspNetCore.Mvc;
using Level_2___Intermediate_Integration.Models;

namespace Level_2___Intermediate_Integration.Controllers
{
    // Example of token replacement in routes
    // [controller] is replaced with "Library"
    // [action] is replaced with the action method name
    [Route("[controller]/[action]")]
    public class LibraryController : Controller
    {
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565", PublicationYear = 1925, Genre = "Fiction" },
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "9780061120084", PublicationYear = 1960, Genre = "Fiction" }
        };

        // GET: Library/Index
        public IActionResult Index()
        {
            return View(_books);
        }

        // GET: Library/Search?query=gatsby
        public IActionResult Search(string query)
        {
            var results = _books.Where(b => 
                b.Title.Contains(query ?? "", StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(query ?? "", StringComparison.OrdinalIgnoreCase)
            ).ToList();

            ViewBag.Query = query;
            return View(results);
        }

        // GET: Library/Statistics
        public JsonResult Statistics()
        {
            var stats = new
            {
                TotalBooks = _books.Count,
                GenreBreakdown = _books.GroupBy(b => b.Genre)
                    .Select(g => new { Genre = g.Key, Count = g.Count() })
                    .ToList(),
                YearRange = new 
                {
                    Oldest = _books.Min(b => b.PublicationYear),
                    Newest = _books.Max(b => b.PublicationYear)
                }
            };

            return Json(stats);
        }
    }
}