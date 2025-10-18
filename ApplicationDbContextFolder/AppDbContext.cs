using Microsoft.EntityFrameworkCore;
using SchoolDemo.Models;

namespace SchoolDemo.ApplicationDbContextFolder
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<_Class> _Classes { get; set; }
        public DbSet<StudentProfile> StudentProfiles { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<Subject> Subjects { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Student>().HasOne(x => x.studentProfile).WithOne(x => x.student);
            modelBuilder.Entity<Teacher>().HasMany(x => x.classes).WithOne(x => x.teacher);
            modelBuilder.Entity<_Class>().HasMany(x => x.Students).WithOne(x => x._class);
            modelBuilder.Entity<Student>().HasMany(x => x.subjects).WithMany(x => x.Students).UsingEntity(j => j.ToTable("StudentSubject"));

            modelBuilder.Entity<Student>().HasData
            (
                new Student { Id = 7, Name = "Mostafa", Email = "user7@gmail.com", Phone = "1234567890", ClassID = 1}
            );
            modelBuilder.Entity<_Class>().HasData
            (
                new _Class { Id = 1, Name = "CS", Capacity = 25, Grade = "Seniors", TeacherID = 1}
            );
            modelBuilder.Entity<Teacher>().HasData
            (
                new Teacher { Id = 1, Name = "Ahmed", Email = "Ahmed@gmail.com", Specialization = "CS"}
            );
        }
    }
}
