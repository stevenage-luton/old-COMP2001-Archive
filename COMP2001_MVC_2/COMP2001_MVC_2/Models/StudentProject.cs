using System;
using System.Collections.Generic;

namespace COMP2001_MVC_2
{
    public partial class StudentProject
    {
        public int StudentProjectId { get; set; }
        public int StudentId { get; set; }
        public int ProjectId { get; set; }

        public virtual Project Project { get; set; }
        public virtual Student Student { get; set; }
    }
}
