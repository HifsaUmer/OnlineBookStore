using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Models;
using OnlineBookStore.Models.Entities;

namespace OnlineBookStore.Controllers
{
    public class BookController : Controller
    {
        private readonly DatabaseContext _context;
        public BookController(DatabaseContext context) {
        _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Books book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Add(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }
        public IActionResult List()
        {
            var books = _context.Books.ToList();
            return View(books);
        }
        public IActionResult Search(string query)
        {
            var books = _context.Books
                .Where(b => b.Title.Contains(query) || b.Authors.Name.Contains(query))
                .ToList();
            return View("List", books);
        }

        public IActionResult FilterByGenre(string genre)
        {
            var books = _context.Books
                .Where(b => b.GenreId == genre)
                .ToList();
            return View("List", books);
        }
        public IActionResult FilterByPriceRange(decimal minPrice, decimal maxPrice)
        {
            var books = _context.Books
                .Where(b => b.Price >= minPrice && b.Price <= maxPrice)
                .ToList();
            return View("List", books);
        }

        public IActionResult SortByPrice(bool ascending = true)
        {
            var books = ascending
                ? _context.Books.OrderBy(b => b.Price).ToList()
                : _context.Books.OrderByDescending(b => b.Price).ToList();
            return View("List", books);
        }
        public IActionResult Edit(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        public IActionResult Edit(Books book)
        {
            if (ModelState.IsValid)
            {
                _context.Books.Update(book);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(book);
        }

        public IActionResult Delete(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            _context.Books.Remove(book);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult Details(int id)
        {
            var book = _context.Books.Find(id);
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        
        public IActionResult Index()
        {
            return View();
        }
    }
}
