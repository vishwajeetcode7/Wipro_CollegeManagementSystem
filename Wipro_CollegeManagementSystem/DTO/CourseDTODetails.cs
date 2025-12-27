namespace Wipro_CollegeManagementSystem.DTO
{
    public class CourseDTODetails
    {
        public int Id { get; set; }
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public string Description { get; set; }
        public int Credits { get; set; }
        public string Department { get; set; }
        public List<ClassScheduleDTO> ClassSchedules { get; set; }
    }
}
