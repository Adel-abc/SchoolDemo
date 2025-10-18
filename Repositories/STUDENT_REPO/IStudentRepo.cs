using SchoolDemo.Models;
using SchoolDemo.Repositories.GENERIC_REPO;

namespace SchoolDemo.Repositories.STUDENT_REPO
{
    public interface IStudentRepo : IGenericRepo<Student>
    {
        Task<Student> GetByEmail(string email);
        Task<List<Student>> GetAllStudentsWithClassWithSubject();
    }
}
