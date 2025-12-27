using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Faculty
    {
        [Key]
        public int FacultyId { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        [Required]
        public string Email { get; set; }

        [Required]
        public string Password { get; set; }

        public string FullName => $"{FirstName} {LastName}";

        public string PhoneNumber { get; set; }

        public string Department { get; set; }

        public ICollection<Course> CoursesTeaching { get; set; }
        public ICollection<ClassSchedule> ClassSchedules { get; set; } = new List<ClassSchedule>();

        public Faculty()
        {
            CoursesTeaching = new List<Course>(); 
        }
    }
}
