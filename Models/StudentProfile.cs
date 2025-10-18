using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolDemo.Models
{
    public class StudentProfile
    {
        [Key]
        public int Id { get; set; }
        [Required, MaxLength(100)]
        public string? Address { get; set; }
        public DateOnly? DateOfBirth { get; set; }
        public int? StudentID { get; set; }
        [ForeignKey(nameof(StudentID))]
        public Student? student { get; set; }
    }
}
