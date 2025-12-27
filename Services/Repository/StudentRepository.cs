using DAL.EntityFramework;
using Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly ApplicationDbContext _context;

        public StudentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Student> GetStudents()
        {
            return _context.Students
                .Include(s => s.Courses)  // Include related Courses
                .ToList();
        }

        public Student GetStudent(int id)
        {
            return _context.Students
                .Include(s => s.Courses)  // Include related Courses
                .FirstOrDefault(s => s.StudentId == id);
        }

        public int InsertStudent(Student student)
        {
            /*student.IsApproved = false;*/ // New students are unapproved by default
            _context.Add(student);
            return _context.SaveChanges();
        }

        public int UpdateStudent(Student student)
        {
            _context.Students.Update(student);
            return _context.SaveChanges();
        }

        public int DeleteStudent(int id)
        {
            var student = _context.Students.Find(id);
            if (student != null)
            {
                _context.Students.Remove(student);
                return _context.SaveChanges();
            }
            return 0;
        }

        public IEnumerable<Student> GetStudentsByCourse(int courseId)
        {
            return _context.Students
                .Where(s => s.Courses.Any(c => c.Id == courseId))
                .ToList();
        }

        //public IEnumerable<Student> GetPendingStudents()
        //{
        //    return _context.Students
        //        .Where(s => !s.IsApproved) // Get students pending approval
        //        .ToList();
        //}

        //public int ApproveStudent(int id)
        //{
        //    var student = _context.Students.Find(id);
        //    if (student != null)
        //    {
        //        student.IsApproved = true;
        //        _context.Students.Update(student);
        //        return _context.SaveChanges();
        //    }
        //    return 0; // No entity found
        //}

        //public int RejectStudent(int id)
        //{
        //    var student = _context.Students.Find(id);
        //    if (student != null)
        //    {
        //        // Optionally, you can either remove or deactivate the student
        //        _context.Students.Remove(student); // Or set a flag if you prefer not to delete
        //        return _context.SaveChanges();
        //    }
        //    return 0; // No entity found
        //}
    }
}
