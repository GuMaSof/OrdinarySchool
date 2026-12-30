using System;
using System.Collections.Generic;

namespace OrdinarySchool.Models;

public partial class GradesStudent
{
    public int GradesStudent1 { get; set; }

    public int? StudentId { get; set; }

    public int? GradeId { get; set; }

    public virtual Grade? Grade { get; set; }

    public virtual Student? Student { get; set; }
}
