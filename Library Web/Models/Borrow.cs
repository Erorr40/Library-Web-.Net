using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Library_Web.Models
{
    public class Borrow
    {
        [Key]
        public int BorrowId { get; set; }
        public DateOnly BorrowDate { get; set; }
        public DateOnly ReturnDate { get; set; }
        public string Status { get; set; }
        public int BookId { get; set; }
        [ForeignKey("BookId")]
        public Book book;
        public int MemberId { get; set; }
        [ForeignKey("MemberId")]
        public Member member;

    }
}
