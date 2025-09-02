using EF_CodeFirst_RelationsTask1.Models.Base;

namespace EF_CodeFirst_RelationsTask1.Models;
public class Operation:BaseEntity
{
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }


    public int StudentId { get; set; }
    public Student Student { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; }

}
