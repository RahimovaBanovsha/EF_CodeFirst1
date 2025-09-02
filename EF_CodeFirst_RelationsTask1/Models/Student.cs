using EF_CodeFirst_RelationsTask1.Enums;
using EF_CodeFirst_RelationsTask1.Models.Base;

namespace EF_CodeFirst_RelationsTask1.Models;
public class Student:BaseEntity
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public int SchoolNumber { get; set; }
    public Gender Gender { get; set; }
    public DateTime BirthDay { get; set; }
    public string PhoneNumber { get; set; }

    public List<Operation> Operations { get; set; }

}
