using System.ComponentModel.DataAnnotations;

namespace Library_Web.Models
{
    public class BorrowViewModel
    {
        public int BorrowId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly BorrowDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly ReturnDate { get; set; }

        [Required]
        public string Status { get; set; } = string.Empty;

        public int BookId { get; set; }

        public int MemberId { get; set; }
    }
}
