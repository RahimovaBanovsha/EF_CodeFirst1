using EF_CodeFirst_RelationsTask1.Models.Base;

namespace EF_CodeFirst_RelationsTask1.Models;
public class Book:BaseEntity
{
    public string Name { get; set; }
    public int PageCount { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; }
    public int BookTypeId { get; set; }
    public BookType BookType { get; set; }
    public List<Operation> Operations { get; set; }

}
