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
    public class GradeRepository : IGradeRepository
    {
        private readonly ApplicationDbContext _context;

        public GradeRepository(ApplicationDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Grade> GetGradesByCourse(int courseId)
        {
            return _context.Grades
                           .Where(g => g.CourseId == courseId)
                           .Include(g => g.Student)
                           .ToList();
        }

        public Grade GetGrade(int studentId, int courseId)
        {
            return _context.Grades
        .Include(g => g.Course)
        .FirstOrDefault(g => g.StudentId == studentId && g.CourseId == courseId);
        }

        public void AddGrade(Grade grade)
        {
            _context.Grades.Add(grade);
            SaveChanges();
        }

        public void UpdateGrade(Grade grade)
        {
            _context.Grades.Update(grade);
            SaveChanges();
        }

        public void SaveChanges()
        {
            _context.SaveChanges();
        }
    }
}
