using Library_Web.Models;
using Library_Web.Repos.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Library_Web.Controllers
{
    public class BookController : Controller
    {
        readonly IBook book;

        public BookController(IBook book)
        {
            this.book = book;
        }

        // GET: BookController
        public ActionResult Index()
        {
            var books = book.ViewBooks()
                .Select(b => new BookViewModel
                {
                    BookId = b.BookId,
                    BookTitle = b.BookTitle,
                    Author = b.Author,
                    AvailableCopies = b.AvailableCopies
                })
                .ToList();

            return View(books);
        }

        // GET: BookController/Details/5
        public ActionResult Details(int id)
        {
            var b = book.ViewBooks().FirstOrDefault(x => x.BookId == id);
            if (b is null) return NotFound();

            var vm = new BookViewModel
            {
                BookId = b.BookId,
                BookTitle = b.BookTitle,
                Author = b.Author,
                AvailableCopies = b.AvailableCopies
            };

            return View(vm);
        }

        // GET: BookController/Create
        public ActionResult Create()
        {
            return View(new BookViewModel());
        }

        // POST: BookController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(BookViewModel vm, IFormCollection collection)
        {
            if (!ModelState.IsValid)
                return View(vm);

            try
            {
                var entity = new Book
                {
                    BookTitle = vm.BookTitle,
                    Author = vm.Author,
                    AvailableCopies = vm.AvailableCopies
                };

                book.CreateBook(entity);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(vm);
            }
        }

        // GET: BookController/Edit/5
        public ActionResult Edit(int id)
        {
            var b = book.ViewBooks().FirstOrDefault(x => x.BookId == id);
            if (b is null) return NotFound();

            var vm = new BookViewModel
            {
                BookId = b.BookId,
                BookTitle = b.BookTitle,
                Author = b.Author,
                AvailableCopies = b.AvailableCopies
            };

            return View(vm);
        }

        // POST: BookController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, BookViewModel vm, IFormCollection collection)
        {
            if (id != vm.BookId) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            try
            {
                var entity = new Book
                {
                    BookId = vm.BookId,
                    BookTitle = vm.BookTitle,
                    Author = vm.Author,
                    AvailableCopies = vm.AvailableCopies
                };

                book.UpdateBook(entity);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View(vm);
            }
        }

        // GET: BookController/Delete/5
        public ActionResult Delete(int id)
        {
            var b = book.ViewBooks().FirstOrDefault(x => x.BookId == id);
            if (b is null) return NotFound();

            var vm = new BookViewModel
            {
                BookId = b.BookId,
                BookTitle = b.BookTitle,
                Author = b.Author,
                AvailableCopies = b.AvailableCopies
            };

            return View(vm);
        }

        // POST: BookController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                book.DeleteBook(id);
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
