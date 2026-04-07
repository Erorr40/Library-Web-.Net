using Library_Web.Models;

namespace Library_Web.Repos.Interfaces
{
    public interface IBook
    {
        public List<Book> ViewBooks();
        public void CreateBook(Book book);

        public void UpdateBook(Book book);

        public void DeleteBook(int id);
    }
}
