using Microsoft.EntityFrameworkCore;

namespace Library_Web.Models
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Borrow> Borrows { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Data Source=(localdb)\MIT;Initial Catalog=LibraryMVC;Integrated Security=True;Trust Server Certificate=True");
        }
    }
}
