using EF_CodeFirst_RelationsTask1.Enums;

namespace EF_CodeFirst_RelationsTask1.Models.Base;
public abstract class BaseEntity
{
    public int Id { get; set; } // -> butun table-larda olacaq PK
    public DataStatus Status { get; set; } = DataStatus.Inserted;
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public DateTime ModifiedDate { get; set; }
   
}
