using Microsoft.AspNetCore.Mvc;
using Level_2___Intermediate_Integration.Models;

namespace Level_2___Intermediate_Integration.Controllers
{
    [Route("library/books")]
    public class BooksController : Controller
    {
        // In-memory data store for demonstration
        private static List<Book> _books = new List<Book>
        {
            new Book { Id = 1, Title = "The Great Gatsby", Author = "F. Scott Fitzgerald", ISBN = "9780743273565", PublicationYear = 1925, Genre = "Fiction" },
            new Book { Id = 2, Title = "To Kill a Mockingbird", Author = "Harper Lee", ISBN = "9780061120084", PublicationYear = 1960, Genre = "Fiction" },
            new Book { Id = 3, Title = "1984", Author = "George Orwell", ISBN = "9780451524935", PublicationYear = 1949, Genre = "Science Fiction" },
            new Book { Id = 4, Title = "Pride and Prejudice", Author = "Jane Austen", ISBN = "9780141439518", PublicationYear = 1813, Genre = "Romance" },
            new Book { Id = 5, Title = "The Hobbit", Author = "J.R.R. Tolkien", ISBN = "9780547928227", PublicationYear = 1937, Genre = "Fantasy" }
        };

        // GET: library/books/list
        [HttpGet("list")]
        public IActionResult List(string searchTerm, string genreFilter)
        {
            var books = _books.AsQueryable();

            // Apply search filter
            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = books.Where(b => 
                    b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
                ViewBag.SearchTerm = searchTerm;
            }

            // Apply genre filter
            if (!string.IsNullOrEmpty(genreFilter))
            {
                books = books.Where(b => b.Genre.Equals(genreFilter, StringComparison.OrdinalIgnoreCase));
                ViewBag.GenreFilter = genreFilter;
            }

            // Get distinct genres for filter dropdown
            ViewBag.Genres = _books.Select(b => b.Genre).Distinct().OrderBy(g => g).ToList();

            return View(books.ToList());
        }

        // GET: library/books/details/1
        [HttpGet("details/{id}")]
        public IActionResult Details(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // GET: library/books/create
        [HttpGet("create")]
        public IActionResult Create()
        {
            return View();
        }

        // POST: library/books/create
        [HttpPost("create")]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Book book)
        {
            if (ModelState.IsValid)
            {
                book.Id = _books.Any() ? _books.Max(b => b.Id) + 1 : 1;
                _books.Add(book);
                
                TempData["SuccessMessage"] = $"Book '{book.Title}' has been successfully added to the library!";
                
                return RedirectToAction(nameof(List));
            }

            return View(book);
        }

        // GET: library/books/edit/1
        [HttpGet("edit/{id}")]
        public IActionResult Edit(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: library/books/edit/1
        [HttpPost("edit/{id}")]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Book book)
        {
            if (id != book.Id)
            {
                return BadRequest();
            }

            if (ModelState.IsValid)
            {
                var existingBook = _books.FirstOrDefault(b => b.Id == id);
                if (existingBook == null)
                {
                    return NotFound();
                }

                existingBook.Title = book.Title;
                existingBook.Author = book.Author;
                existingBook.ISBN = book.ISBN;
                existingBook.PublicationYear = book.PublicationYear;
                existingBook.Genre = book.Genre;

                TempData["SuccessMessage"] = $"Book '{book.Title}' has been successfully updated!";
                
                return RedirectToAction(nameof(List));
            }

            return View(book);
        }

        // GET: library/books/delete/1
        [HttpGet("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            
            if (book == null)
            {
                return NotFound();
            }

            return View(book);
        }

        // POST: library/books/delete/1
        [HttpPost("delete/{id}"), ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            
            if (book == null)
            {
                return NotFound();
            }

            _books.Remove(book);
            TempData["SuccessMessage"] = $"Book '{book.Title}' has been successfully deleted!";
            
            return RedirectToAction(nameof(List));
        }

        // API endpoint: library/books/api/search
        [HttpGet("api/search")]
        public JsonResult SearchBooks(string searchTerm, string genreFilter)
        {
            var books = _books.AsQueryable();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                books = books.Where(b => 
                    b.Title.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    b.Author.Contains(searchTerm, StringComparison.OrdinalIgnoreCase));
            }

            if (!string.IsNullOrEmpty(genreFilter))
            {
                books = books.Where(b => b.Genre.Equals(genreFilter, StringComparison.OrdinalIgnoreCase));
            }

            var result = books.Select(b => new 
            {
                b.Id,
                b.Title,
                b.Author,
                b.ISBN,
                b.PublicationYear,
                b.Genre
            }).ToList();

            return Json(new { success = true, data = result, count = result.Count });
        }

        // API endpoint: library/books/api/details/1
        [HttpGet("api/details/{id}")]
        public JsonResult GetBookDetails(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            
            if (book == null)
            {
                return Json(new { success = false, message = "Book not found" });
            }

            return Json(new { success = true, data = book });
        }
    }
}