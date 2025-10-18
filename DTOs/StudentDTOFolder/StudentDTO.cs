using System.ComponentModel.DataAnnotations;

namespace SchoolDemo.DTOs.StudentDTOFolder
{
    public class StudentDTO
    {
        public string? Name { get; set; }
        [Required, EmailAddress]
        public string? Email { get; set; }
        [Required, Phone]
        public string? Phone { get; set; }
        public StudentProfileDTO? profileDTO { get; set; }
    }
    public class StudentProfileDTO
    {
        public string? Address { get; set; }
        public DateOnly? DateOfBirth { get; set; }
    }

}
