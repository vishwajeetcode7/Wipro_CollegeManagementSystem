using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Repository
{
    public interface IGradeRepository
    {
        IEnumerable<Grade> GetGradesByCourse(int courseId);
        Grade GetGrade(int studentId, int courseId);
        void AddGrade(Grade grade);
        void UpdateGrade(Grade grade);
        void SaveChanges();
    }
}
