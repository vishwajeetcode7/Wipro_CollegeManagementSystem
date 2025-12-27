using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Wipro_CollegeManagementSystem.DTO
{
    public class FacultyDTOCreate
    {
        [HiddenInput]
        public int FacultyId { get; set; }
        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }

        public string FullName => $"{FirstName} {LastName}";
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        [Required]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; }
        [Required]
        public string PhoneNumber { get; set; }
        [Required]
        public string Department { get; set; }
        public List<int> SelectedCourseIds { get; set; }
        public List<CourseDTO> CoursesTeaching { get; set; }
        public FacultyDTOCreate()
        {
            SelectedCourseIds = new List<int>();
            CoursesTeaching = new List<CourseDTO>();
        }
    }
}
