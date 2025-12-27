using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface ICourseRepository
    {
        IEnumerable<Course> GetCourses();
        Course GetCourse(int id);
        int InsertCourse(Course course);
        int UpdateCourse(Course course);
        int DeleteCourse(int id);
        string GetCourseName(int courseId);
        IEnumerable<Course> GetCoursesByIds(IEnumerable<int> courseIds);
        IEnumerable<Course> GetCoursesByDepartment(string department);
    }
}
