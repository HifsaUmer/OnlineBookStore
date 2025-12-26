using Microsoft.AspNetCore.Mvc;
using OnlineBookStore.Models;
using OnlineBookStore.Models.Entities;

namespace OnlineBookStore.Controllers
{
    public class GenresController : Controller
    {
        private readonly DatabaseContext _context;
        public GenresController(DatabaseContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(genres genre)
        {
            if (ModelState.IsValid)
            {
                _context.Genres.Add(genre);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(genre);
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
