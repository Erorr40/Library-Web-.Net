using System.ComponentModel.DataAnnotations;

namespace Library_Web.Models
{
    public class MemberViewModel
    {
        public int MemberId { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Email { get; set; } = string.Empty;
    }
}
