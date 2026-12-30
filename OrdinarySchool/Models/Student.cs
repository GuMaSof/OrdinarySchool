using System;
using System.Collections.Generic;

namespace OrdinarySchool.Models;

public partial class Student
{
    public int StudentId { get; set; }

    public string FirstName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string? PersonalId { get; set; }

    public virtual ICollection<Class> Classes { get; set; } = new List<Class>();

    public virtual ICollection<GradesStudent> GradesStudents { get; set; } = new List<GradesStudent>();
}
