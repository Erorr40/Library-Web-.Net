using System.ComponentModel.DataAnnotations;

namespace Library_Web.Models
{
    public class BookViewModel
    {
        public int BookId { get; set; }

        [Required]
        public string BookTitle { get; set; } = string.Empty;

        [Required]
        public string Author { get; set; } = string.Empty;

        public int AvailableCopies { get; set; }
    }
}
