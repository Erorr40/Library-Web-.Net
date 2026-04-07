using System.ComponentModel.DataAnnotations;

namespace Library_Web.Models
{
    public class Book
    {
        [Key]
        public int BookId { get; set; }
        public string BookTitle { get; set; }
        public string Author { get; set; }
        public int AvailableCopies { get; set; }
        public List<Borrow> borrow;
    }
}
