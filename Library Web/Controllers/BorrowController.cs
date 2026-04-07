using Library_Web.Models;
using Library_Web.Repos.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Library_Web.Controllers
{
    public class BorrowController : Controller
    {
        readonly IBorrow borrow;
        readonly IMember member;
        readonly IBook book;

        public BorrowController(IBorrow borrow, IMember member, IBook book)
        {
            this.borrow = borrow;
            this.member = member;
            this.book = book;
        }

        void LoadCreateData(int selectedMemberId = 0, int selectedBookId = 0, string selectedStatus = "")
        {
            ViewBag.MemberList = new SelectList(member.GetAllMembers(), "MemberId", "Name", selectedMemberId == 0 ? null : selectedMemberId);
            ViewBag.BookList = new SelectList(book.ViewBooks(), "BookId", "BookTitle", selectedBookId == 0 ? null : selectedBookId);
            ViewBag.StatusList = new List<SelectListItem>
            {
                new SelectListItem { Value = "Borrowed", Text = "Borrowed", Selected = selectedStatus == "Borrowed" },
                new SelectListItem { Value = "Available", Text = "Available", Selected = selectedStatus == "Available" }
            };
        }

        // GET: BorrowController
        public ActionResult Index(string status)
        {
            ViewBag.Status = status;
            return View(borrow.FilterBorrow(status));
        }

        // GET: BorrowController/Details/5
        public ActionResult Details(int id)
        {
            var b = borrow.GetBorrow().FirstOrDefault(x => x.BorrowId == id);
            if (b is null) return NotFound();
            return View(b);
        }

        // GET: BorrowController/Create
        public ActionResult Create()
        {
            LoadCreateData();
            return View();
        }

        // POST: BorrowController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Borrow b)
        {
            if (!ModelState.IsValid)
            {
                LoadCreateData(b.MemberId, b.BookId, b.Status);
                return View(b);
            }

            borrow.BorrowBook(b);
            return RedirectToAction(nameof(Index));
        }

        // GET: BorrowController/Edit/5
        public ActionResult Edit(int id)
        {
            var b = borrow.GetBorrow().FirstOrDefault(x => x.BorrowId == id);
            if (b is null) return NotFound();
            LoadCreateData(b.MemberId, b.BookId, b.Status);
            return View(b);
        }

        // POST: BorrowController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, Borrow b)
        {
            if (id != b.BorrowId) return BadRequest();
            if (!ModelState.IsValid)
            {
                LoadCreateData(b.MemberId, b.BookId, b.Status);
                return View(b);
            }

            borrow.UpdateReturn(b);
            return RedirectToAction(nameof(Index));
        }

        // GET: BorrowController/Delete/5
        public ActionResult Delete(int id)
        {
            var b = borrow.GetBorrow().FirstOrDefault(x => x.BorrowId == id);
            if (b is null) return NotFound();
            return View(b);
        }

        // POST: BorrowController/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            borrow.DeleteBorrow(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
