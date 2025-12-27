using System.ComponentModel.DataAnnotations;

namespace Wipro_CollegeManagementSystem.DTO
{
    public class StudentLoginDTO
    {
        public Int64 StudentId { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Email is Required")]
        public string Email { get; set; }
    }
}
