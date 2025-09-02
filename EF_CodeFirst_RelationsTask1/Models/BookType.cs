using EF_CodeFirst_RelationsTask1.Models.Base;

namespace EF_CodeFirst_RelationsTask1.Models;
public class BookType:BaseEntity
{
    public string Name { get; set; }
    public List<Book> Books { get; set; }
}
