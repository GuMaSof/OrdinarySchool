using System;
using System.Collections.Generic;

namespace OrdinarySchool.Models;

public partial class Grade
{
    public int GradeId { get; set; }

    public string Grade1 { get; set; } = null!;

    public DateOnly? GradeDate { get; set; }

    public virtual ICollection<GradesStudent> GradesStudents { get; set; } = new List<GradesStudent>();
}
