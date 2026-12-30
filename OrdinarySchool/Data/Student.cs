using System;
using System.Collections.Generic;

namespace OrdinarySchool.Data;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? PersonalId { get; set; }

    public int? ClassId { get; set; }

    public virtual Class? Class { get; set; }

    public virtual ICollection<GradesStudent> GradesStudents { get; set; } = new List<GradesStudent>();
}
