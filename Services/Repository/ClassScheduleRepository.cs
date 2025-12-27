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
    public class ClassScheduleRepository : IClassScheduleRepository
    {
        private readonly ApplicationDbContext _context;

        public ClassScheduleRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IEnumerable<ClassSchedule> GetClassSchedules()
        {
            return _context.ClassSchedules
                .Include(cs => cs.Course)
                .Include(cs => cs.Faculty)
                .ToList();
        }

        public ClassSchedule GetClassSchedule(int id)
        {
            return _context.ClassSchedules
                .Include(cs => cs.Course)
                .Include(cs => cs.Faculty)
                .FirstOrDefault(cs => cs.Id == id);
        }

        public int InsertClassSchedule(ClassSchedule schedule)
        {
            _context.ClassSchedules.Add(schedule);
            return _context.SaveChanges();
        }

        public int UpdateClassSchedule(ClassSchedule schedule)
        {
            _context.ClassSchedules.Update(schedule);
            return _context.SaveChanges();
        }

        public int DeleteClassSchedule(int id)
        {
            var schedule = _context.ClassSchedules.Find(id);
            if (schedule != null)
            {
                _context.ClassSchedules.Remove(schedule);
                return _context.SaveChanges();
            }
            return 0;
        }
        public IEnumerable<ClassSchedule> GetClassSchedulesByFaculty(int facultyId)
        {
            return _context.ClassSchedules
                .Include(s => s.Course)
                .Include(s => s.Faculty)
                .Where(s => s.FacultyId == facultyId)
                .ToList();
        }
        public IEnumerable<ClassSchedule> GetClassSchedulesByCourse(int courseId)
        {
            return _context.ClassSchedules
                .Include(cs => cs.Faculty)
                .Include(cs => cs.Course)
                .Where(cs => cs.CourseId == courseId)
                .ToList();
        }
    }
}
