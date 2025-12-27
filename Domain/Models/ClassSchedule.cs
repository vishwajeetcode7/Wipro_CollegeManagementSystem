using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class ClassSchedule
    {
        [Key]
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int FacultyId { get; set; }
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Classroom { get; set; }

        public Course Course { get; set; }
        public Faculty Faculty { get; set; }
    }
}
