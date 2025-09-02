using EF_CodeFirst_RelationsTask1.Models;
using Microsoft.EntityFrameworkCore;

namespace EF_CodeFirst_RelationsTask1.Context;
public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Data Source=DESKTOP-62EVTTD\\SQLEXPRESS;Initial Catalog=Library;Integrated Security=True;Connect Timeout=30;Trust Server Certificate=True;");
        base.OnConfiguring(optionsBuilder);
    }
    public DbSet<Author> Authors { get; set; }
    public DbSet<Book> Books { get; set; }
    public DbSet<BookType> BookTypes { get; set; }
    public DbSet<Operation> Operations { get; set; }
    public DbSet<Student> Students { get; set; }

}
