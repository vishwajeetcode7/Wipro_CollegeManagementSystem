using Domain.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Wipro_CollegeManagementSystem.DTO
{
    public class StudentDTOCreate
    {
        [HiddenInput]
        public int StudentId { get; set; }

        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        [Display(Name = "Email Address")]
        public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Address")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "Phone Number")]
        public string PhoneNumber { get; set; }

        [Required]
        [Display(Name = "Major")]
        public string Major { get; set; }

        //[Display(Name = "Approved")]
        //public bool IsApproved { get; set; }

        [Display(Name = "Courses")]
        public List<int> SelectedCourseIds { get; set; }
        public ICollection<CourseDTO> Courses { get; set; }

        public StudentDTOCreate()
        {
            SelectedCourseIds = new List<int>();
            Courses = new List<CourseDTO>();
        }
    }
}
