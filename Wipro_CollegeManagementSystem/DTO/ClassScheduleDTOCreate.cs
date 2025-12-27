namespace Wipro_CollegeManagementSystem.DTO
{
    public class ClassScheduleDTOCreate
    {
        public int Id { get; set; }
        public int CourseId { get; set; }
        public int FacultyId { get; set; }
        public string DayOfWeek { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Classroom { get; set; }
    }
}
