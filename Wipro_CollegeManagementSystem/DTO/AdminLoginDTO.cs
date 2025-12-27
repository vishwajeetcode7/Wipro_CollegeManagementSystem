using System.ComponentModel.DataAnnotations;

namespace Wipro_CollegeManagementSystem.DTO
{
    public class AdminLoginDTO
    {
        public Int64 AdminId { get; set; }
        [DataType(DataType.Password)]
        [Required(ErrorMessage = "Password is Required")]
        public string Password { get; set; }
        [DataType(DataType.EmailAddress)]
        [Required(ErrorMessage = "Email is Required")]
        public string Email { get; set; }
    }
}
