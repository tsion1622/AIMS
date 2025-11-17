using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AIMS.Models;

public partial class Employee
{
    [StringLength(45)]
    [DisplayName("Full Name")]
    public string FullName => $"{FirstName} {MiddleName}".Trim();

}
