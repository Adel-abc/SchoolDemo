using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SchoolDemo.Models
{
    [Index(nameof(Name), IsUnique = true)]
    public class _Class
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string? Name { get; set; }
        [Required]
        public string? Grade { get; set; }
        [Required, MinLength(1)]
        public int? Capacity { get; set; }
        public int TeacherID { get; set; }
        [ForeignKey(nameof(TeacherID))]
        public Teacher teacher { get; set; }
        public List<Student> Students { get; set; }
    }
}
