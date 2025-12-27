using Microsoft.AspNetCore.Mvc;

namespace Wipro_CollegeManagementSystem.DTO
{
    public class FacultyDTO
    {
        public int FacultyId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName => $"{FirstName} {LastName}";
        public string Password { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Department { get; set; }
        public List<CourseDTO> CoursesTeachingDetails { get; set; }
        public List<ClassScheduleDTO> ClassSchedules { get; set; }
    }
}
