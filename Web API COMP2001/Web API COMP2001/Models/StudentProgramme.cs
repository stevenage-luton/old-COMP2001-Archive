using System;
using System.Collections.Generic;

namespace COMP2001_MVC_2
{
    public partial class StudentProgramme
    {
        public int StudentProgrammeId { get; set; }
        public int StudentId { get; set; }
        public int ProgrammeId { get; set; }

        public virtual Programme Programme { get; set; }
        public virtual Student Student { get; set; }
    }
}
