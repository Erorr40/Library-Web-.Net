using System.ComponentModel.DataAnnotations;

namespace Library_Web.Models
{
    public class Member
    {
        [Key]
        public int MemberId { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public List<Borrow> borrow;
    }
}
