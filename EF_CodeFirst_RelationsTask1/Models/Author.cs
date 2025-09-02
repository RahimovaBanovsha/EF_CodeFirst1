using EF_CodeFirst_RelationsTask1.Models.Base;

namespace EF_CodeFirst_RelationsTask1.Models;
public class Author:BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public List<Book> Books { get; set; }
}
