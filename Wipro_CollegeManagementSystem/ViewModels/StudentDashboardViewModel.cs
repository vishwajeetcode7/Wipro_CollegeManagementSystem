using Wipro_CollegeManagementSystem.DTO;

namespace Wipro_CollegeManagementSystem.ViewModels
{
    public class StudentDashboardViewModel
    {
        public StudentDTO Student { get; set; }
        public IEnumerable<ClassScheduleDTO> ClassSchedules { get; set; }
        public List<GradeDTO> Grades { get; set; }
    }
}
