using System.ComponentModel.DataAnnotations;

namespace SchoolDemo.DTOs.StudentDTOFolder
{
    public class RetriveStudents
    {
        public string? Name { get; set; }
        [Required, EmailAddress]
        public string? Email { get; set; }
        [Required, Phone]
        public string? Phone { get; set; }
        public StudentClass? stuClass {  get; set; }
        public List<StudentSub>? studentSubjects { get; set; } = new List<StudentSub>();
    }
    public class StudentClass
    {
        public string? Name { get; set; }
        [Required]
        public string? Grade { get; set; }
    }
    public class StudentSub
    {
        public string? Name { get; set; }
        [Required]
        public string? Code { get; set; }
        [MaxLength(100)]
        public string? Description { get; set; }
    }

}
