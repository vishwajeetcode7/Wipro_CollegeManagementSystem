using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface IFacultyRepository
    {
        IEnumerable<Faculty> GetFaculties();
        Faculty GetFaculty(int id);
        int InsertFaculty(Faculty faculty);
        int UpdateFaculty(Faculty faculty);
        int DeleteFaculty(int id);
        IEnumerable<Faculty> GetFacultiesByCourse(int courseId);
        IEnumerable<Faculty> GetFacultiesByDepartment(string department);
    }
}
