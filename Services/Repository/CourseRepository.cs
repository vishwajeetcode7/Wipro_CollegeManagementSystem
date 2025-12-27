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
    public class CourseRepository : ICourseRepository
    {
        private readonly ApplicationDbContext _context;

        public CourseRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Course> GetCoursesByIds(IEnumerable<int> courseIds)
        {
            return _context.Courses
                .Where(c => courseIds.Contains(c.Id))
                .ToList();
        }
        public IEnumerable<Course> GetCourses()
        {
            return _context.Courses.ToList();
        }

        public Course GetCourse(int id)
        {
            return _context.Courses
                .FirstOrDefault(c => c.Id == id);
        }

        public int InsertCourse(Course course)
        {
            _context.Courses.Add(course);
            return _context.SaveChanges();
        }

        public int UpdateCourse(Course course)
        {
            _context.Courses.Update(course);
            return _context.SaveChanges();
        }

        public int DeleteCourse(int id)
        {
            var course = _context.Courses.Find(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                return _context.SaveChanges();
            }
            return 0;
        }
        public IEnumerable<Course> GetCoursesByDepartment(string department)
        {
            return _context.Courses.Where(c => c.Department == department).ToList();
        }
        public string GetCourseName(int courseId)
        {
            var course = _context.Courses
                                 .Where(c => c.Id == courseId)
                                 .Select(c => c.CourseName) 
                                 .FirstOrDefault();

            return course;
        }

    }
}
