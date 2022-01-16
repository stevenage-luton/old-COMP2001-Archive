using System;
using System.Collections.Generic;

namespace COMP2001_MVC_2
{
    public partial class Programme
    {
        public Programme()
        {
            StudentProgrammes = new HashSet<StudentProgramme>();
        }

        public int ProgrammeId { get; set; }
        public string ProgrammeTitle { get; set; }
        public string ProgrammeCode { get; set; }

        public virtual ICollection<StudentProgramme> StudentProgrammes { get; set; }
    }
}
