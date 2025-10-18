using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolDemo.Models
{
    [Index(nameof(Email), IsUnique = true)]
    public class Student
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required, EmailAddress]
        public string? Email { get; set; }
        [Required, Phone]
        public string Phone { get; set; }
        public StudentProfile? studentProfile { get; set; }
        public List<Subject>? subjects { get; set; }
        public int? ClassID { get; set; }
        [ForeignKey(nameof(ClassID))]
        public _Class? _class { get; set; }
    }
}
