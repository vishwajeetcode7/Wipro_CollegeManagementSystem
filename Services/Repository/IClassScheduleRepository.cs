using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface IClassScheduleRepository
    {
        IEnumerable<ClassSchedule> GetClassSchedules();
        ClassSchedule GetClassSchedule(int id);
        int InsertClassSchedule(ClassSchedule schedule);
        int UpdateClassSchedule(ClassSchedule schedule);
        int DeleteClassSchedule(int id);
        IEnumerable<ClassSchedule> GetClassSchedulesByFaculty(int facultyId);
        IEnumerable<ClassSchedule> GetClassSchedulesByCourse(int courseId);
    }
}
