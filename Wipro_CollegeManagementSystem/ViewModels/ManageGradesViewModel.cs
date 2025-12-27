namespace Wipro_CollegeManagementSystem.ViewModels
{
    public class ManageGradesViewModel
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; }
        public List<StudentGradeViewModel> Grades { get; set; }
    }
}
