using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using IndexAttribute = Microsoft.EntityFrameworkCore.IndexAttribute;
using Microsoft.EntityFrameworkCore;

namespace AIMS.Models;

public partial class Employee
{
    [StringLength(45)]
    [DisplayName("Full Name")]
    public string FullName => $"{FirstName} {MiddleName}".Trim();

}
