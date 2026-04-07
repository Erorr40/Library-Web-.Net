using Library_Web.Models;
using Library_Web.Repos.Interfaces;

namespace Library_Web.Repos
{
    public class BorrowRepo : IBorrow
    {
        readonly AppDbContext _db;
        public BorrowRepo(AppDbContext db)
        {
            _db = db;
        }

        public void BorrowBook(Borrow borrow)
        {
            var selectedBook = _db.Books.Find(borrow.BookId);
            var selectedMember = _db.Members.Find(borrow.MemberId);

            if (selectedBook.AvailableCopies <= 0)
                throw new InvalidOperationException("No available copies for this book.");

            selectedBook.AvailableCopies--;
            _db.Borrows.Add(borrow);
            _db.SaveChanges();
        }

        public void DeleteBorrow(int Id)
        {
            var b = _db.Books.Find(Id);
            b.AvailableCopies++;
            _db.Borrows.Remove(_db.Borrows.Find(Id));
            _db.SaveChanges();
        }

        public List<Borrow> FilterBorrow(string filter)
        {
            if (string.IsNullOrEmpty(filter)) return _db.Borrows.ToList();
            return _db.Borrows.Where(b => b.Status.Contains(filter)).ToList();
        }

        public List<Borrow> GetBorrow()
        {
            return _db.Borrows.ToList();
        }

        public void UpdateReturn(Borrow borrow)
        {
            _db.Borrows.Update(borrow);
            _db.SaveChanges();
        }
    }
}
