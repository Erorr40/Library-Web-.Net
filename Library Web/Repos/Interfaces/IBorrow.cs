using Library_Web.Models;

namespace Library_Web.Repos.Interfaces
{
    public interface IBorrow
    {
        public List<Borrow> GetBorrow();
        public void BorrowBook(Borrow borrow);
        public List<Borrow> FilterBorrow(string filter);
        public void UpdateReturn(Borrow borrow);
        public void DeleteBorrow(int Id);
    }
}
