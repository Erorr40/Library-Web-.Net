using Library_Web.Models;
using Library_Web.Repos.Interfaces;

namespace Library_Web.Repos
{
    public class BookRepo : IBook
    {
        readonly AppDbContext db;
        public BookRepo(AppDbContext db)
        {
            this.db = db;
        }
        public void CreateBook(Book book)
        {
            db.Books.Add(book);
            db.SaveChanges();

        }

        public void DeleteBook(int id)
        {
            var temp = db.Books.Find(id);
            if (temp != null) 
            db.Books.Remove(temp);
            db.SaveChanges();
        }

        public void UpdateBook(Book book)
        {
            db.Books.Update(book);
            db.SaveChanges();
        }

        public List<Book> ViewBooks()
        {
            return db.Books.ToList();
        }
    }
}
