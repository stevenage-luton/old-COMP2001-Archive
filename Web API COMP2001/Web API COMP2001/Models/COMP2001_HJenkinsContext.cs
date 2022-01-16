using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace COMP2001_MVC_2
{
    public partial class COMP2001_HJenkinsContext : DbContext
    {
        public COMP2001_HJenkinsContext()
        {
        }

        public COMP2001_HJenkinsContext(DbContextOptions<COMP2001_HJenkinsContext> options)
            : base(options)
        {
        }


        public virtual DbSet<Programme> Programmes { get; set; }
        public virtual DbSet<Project> Projects { get; set; }
        public virtual DbSet<Student> Students { get; set; }
        public virtual DbSet<StudentProgramme> StudentProgrammes { get; set; }
        public virtual DbSet<StudentProject> StudentProjects { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Server=socem1.uopnet.plymouth.ac.uk;Database=COMP2001_HJenkins;User Id=HJenkins; Password=FiuR393*");
            }
        }

        //protected void CreateProgramme(string ProgrammeCode, string Title)
        //{
        //    var context = new COMP2001_HJenkinsContext();

        //    context.Database.ExecuteSqlCommand("Create_Programme @Programme_Code, @Title", parameters: new[] { ProgrammeCode, Title });
        //}

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Programme>(entity =>
            {
                entity.ToTable("Programme");

                entity.Property(e => e.ProgrammeId).HasColumnName("ProgrammeID");

                entity.Property(e => e.ProgrammeCode)
                    .IsRequired()
                    .HasMaxLength(32)
                    .IsUnicode(false);

                entity.Property(e => e.ProgrammeTitle)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Project>(entity =>
            {
                entity.ToTable("Project");

                entity.Property(e => e.ProjectId)
                    //.ValueGeneratedNever()
                    .HasColumnName("ProjectID");

                entity.Property(e => e.ProjectDescription)
                    .IsRequired()
                    .HasMaxLength(512)
                    .IsUnicode(false);

                entity.Property(e => e.ProjectTitle)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<Student>(entity =>
            {
                entity.ToTable("Student");

                entity.Property(e => e.StudentId)
                    .ValueGeneratedNever()
                    .HasColumnName("StudentID");

                entity.Property(e => e.StudentFirstName)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);

                entity.Property(e => e.StudentLastName)
                    .IsRequired()
                    .HasMaxLength(256)
                    .IsUnicode(false);
            });

            modelBuilder.Entity<StudentProgramme>(entity =>
            {
                entity.Property(e => e.StudentProgrammeId)
                    .ValueGeneratedNever()
                    .HasColumnName("StudentProgrammeID");

                entity.Property(e => e.ProgrammeId).HasColumnName("ProgrammeID");

                entity.Property(e => e.StudentId).HasColumnName("StudentID");

                entity.HasOne(d => d.Programme)
                    .WithMany(p => p.StudentProgrammes)
                    .HasForeignKey(d => d.ProgrammeId)
                    .HasConstraintName("fk_StudentProgrammes_ProjectID");

                entity.HasOne(d => d.Student)
                    .WithMany(p => p.StudentProgrammes)
                    .HasForeignKey(d => d.StudentId)
                    .HasConstraintName("fk_StudentProgrammes_StudentID");
            });

            modelBuilder.Entity<StudentProject>(entity =>
            {
                entity.Property(e => e.StudentProjectId)
                    .ValueGeneratedNever()
                    .HasColumnName("StudentProjectID");

                entity.Property(e => e.ProjectId).HasColumnName("ProjectID");

                entity.Property(e => e.StudentId).HasColumnName("StudentID");

                entity.HasOne(d => d.Project)
                    .WithMany(p => p.StudentProjects)
                    .HasForeignKey(d => d.ProjectId)
                    .HasConstraintName("fk_StudentProjects_ProjectID");

                entity.HasOne(d => d.Student)
                    .WithMany(p => p.StudentProjects)
                    .HasForeignKey(d => d.StudentId)
                    .HasConstraintName("fk_StudentProjects_StudentID");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);

    }
}
