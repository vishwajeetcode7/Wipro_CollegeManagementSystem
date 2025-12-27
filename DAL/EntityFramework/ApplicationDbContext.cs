using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.EntityFramework
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Faculty> Faculties { get; set; }
        public DbSet<ClassSchedule> ClassSchedules { get; set; }
        public DbSet<Grade> Grades { get; set; }
        public DbSet<Admin> Admins { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>()
                .HasMany(s => s.Courses)
                .WithMany(c => c.Students)
                .UsingEntity(j => j.ToTable("StudentCourses"));

            modelBuilder.Entity<Faculty>()
                .HasMany(f => f.ClassSchedules)
                .WithOne(cs => cs.Faculty)
                .HasForeignKey(cs => cs.FacultyId);

            modelBuilder.Entity<Course>()
                .HasMany(c => c.ClassSchedules)
                .WithOne(cs => cs.Course)
                .HasForeignKey(cs => cs.CourseId);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Student)
                .WithMany()
                .HasForeignKey(g => g.StudentId);

            modelBuilder.Entity<Grade>()
                .HasOne(g => g.Course)
                .WithMany()
                .HasForeignKey(g => g.CourseId);

            modelBuilder.Entity<Faculty>()
                .HasMany(f => f.CoursesTeaching)
                .WithMany(c => c.FacultiesTeaching)
                .UsingEntity(j => j.ToTable("FacultyCourses"));

        }
    }
}
