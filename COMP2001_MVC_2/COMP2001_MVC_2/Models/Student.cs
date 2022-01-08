using System;
using System.Collections.Generic;

namespace COMP2001_MVC_2
{
    public partial class Student
    {
        public Student()
        {
            StudentProgrammes = new HashSet<StudentProgramme>();
            StudentProjects = new HashSet<StudentProject>();
        }

        public int StudentId { get; set; }
        public string StudentFirstName { get; set; }
        public string StudentLastName { get; set; }

        public virtual ICollection<StudentProgramme> StudentProgrammes { get; set; }
        public virtual ICollection<StudentProject> StudentProjects { get; set; }
    }
}
