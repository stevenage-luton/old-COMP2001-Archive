using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace COMP2001_MVC_2
{
    public partial class Project
    {
        public Project()
        {
            StudentProjects = new HashSet<StudentProject>();
        }
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ProjectId { get; set; }
        public string ProjectTitle { get; set; }
        public string ProjectDescription { get; set; }
        public short ProjectYear { get; set; }
        public byte[] ProjectThumbnailImage { get; set; }
        public byte[] ProjectPosterImage { get; set; }

        public virtual ICollection<StudentProject> StudentProjects { get; set; }
    }
}
