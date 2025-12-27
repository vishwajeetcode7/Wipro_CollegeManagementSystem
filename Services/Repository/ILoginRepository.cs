using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface ILoginRepository
    {
        IEnumerable<Admin> GetAdmins();
        IEnumerable<Student> GetStudents();
        IEnumerable<Faculty> GetFaculties();
    }
}
