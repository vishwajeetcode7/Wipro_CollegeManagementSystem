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
    public class FacultyRepository : IFacultyRepository
    {
        private readonly ApplicationDbContext _context;

        public FacultyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<Faculty> GetFaculties()
        {
            return _context.Faculties.Include(f => f.CoursesTeaching).ToList();
        }

        public Faculty GetFaculty(int id)
        {
            return _context.Faculties.Include(f => f.CoursesTeaching).FirstOrDefault(f => f.FacultyId == id);
        }

        public int InsertFaculty(Faculty faculty)
        {
            _context.Add(faculty);
            return _context.SaveChanges();
        }

        public int UpdateFaculty(Faculty faculty)
        {
            _context.Faculties.Update(faculty);
            return _context.SaveChanges();
        }

        public int DeleteFaculty(int id)
        {
            var faculty = _context.Faculties.Find(id);
            if (faculty != null)
            {
                _context.Faculties.Remove(faculty);
                return _context.SaveChanges();
            }
            return 0; // No entity found
        }
        public IEnumerable<Faculty> GetFacultiesByDepartment(string department)
        {
            return _context.Faculties
                .Include(f => f.CoursesTeaching) // Include the courses being taught
                .Where(f=> f.Department==department)
                .ToList();
        }
        public IEnumerable<Faculty> GetFacultiesByCourse(int courseId)
        {
            return _context.Faculties
                .Where(s => s.CoursesTeaching.Any(c => c.Id == courseId))
                .ToList();
        }
    }
}
