using Microsoft.EntityFrameworkCore;
using SchoolDemo.ApplicationDbContextFolder;
using SchoolDemo.Models;
using SchoolDemo.Repositories.GENERIC_REPO;

namespace SchoolDemo.Repositories.STUDENT_REPO
{
    public class StudentRepo : GenericRepo<Student>, IStudentRepo
    {
        public StudentRepo(AppDbContext context) :base(context) { }

        public async Task<List<Student>> GetAllStudentsWithClassWithSubject()
        {
            return await _context.Students.Include(x => x._class).Include(x => x.subjects).ToListAsync();
        }

        public async Task<Student> GetByEmail(string email)
        {
            return await _context.Students.FirstOrDefaultAsync(x => x.Email == email);
        }

    }
}
