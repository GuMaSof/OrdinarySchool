using System;
using System.Collections.Generic;

namespace OrdinarySchool.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public string Profession { get; set; } = null!;

    public string EmployeeName { get; set; } = null!;

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();
}
