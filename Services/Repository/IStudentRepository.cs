using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetStudents();
        Student GetStudent(int id);
        int InsertStudent(Student student);
        int UpdateStudent(Student student);
        int DeleteStudent(int id);
        IEnumerable<Student> GetStudentsByCourse(int courseId);
        //IEnumerable<Student> GetPendingStudents();
        //int ApproveStudent(int id);
        //int RejectStudent(int id);
    }
}
