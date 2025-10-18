using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SchoolDemo.DTOs.StudentDTOFolder;
using SchoolDemo.Models;
using SchoolDemo.Repositories.GENERIC_REPO;
using SchoolDemo.Repositories.STUDENT_REPO;

namespace SchoolDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepo _stuRepo;
        private readonly IGenericRepo<StudentProfile> _stuprof;
        public StudentController(IStudentRepo stuRepo, IGenericRepo<StudentProfile> stuprof)
        {
            _stuRepo = stuRepo;
            _stuprof = stuprof;
        }

        [HttpPost("/AddStudentWithProfile")]
        public async Task<IActionResult> Add(StudentDTO dto)
        {
            if (dto.Email == null)
                return BadRequest();
            var stu = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Phone = dto.Phone
            };
            var stupro = new StudentProfile
            {
                Address = dto.profileDTO?.Address ?? "Defalue Value",
                DateOfBirth = dto.profileDTO?.DateOfBirth ?? new DateOnly(year: 2008, month: 3, day: 15),
            };
            var check  = await _stuRepo.GetByEmail(dto.Email);
            if (check != null)
                return BadRequest("Email Is Registered.");
            await _stuRepo.Add(stu);
            var query = await _stuRepo.GetByEmail(dto.Email);
            stupro.StudentID = query.Id;
            await _stuprof.Add(stupro);
            return Ok("Student Added.");
        }

        [HttpGet("/GetStudentsWithClassWithSubjects")]
        public async Task<IActionResult> getStudentWithAllInfo()
        {
            var s = await _stuRepo.GetAllStudentsWithClassWithSubject();
            var res = s.Select(x => new RetriveStudents
            {
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,    
                stuClass = new StudentClass()
                {
                    Name = x._class.Name,
                    Grade = x._class.Grade,
                },
                studentSubjects = x.subjects.Select(c => new StudentSub()
                {
                    Name = c.Name,
                    Code = c.Code,
                    Description = c.Description
                }).ToList()
            }).OrderBy(a => a.stuClass.Grade).ToList();
            return Ok(res);
        }
        //[HttpGet("/GatStudent")]
    }
}
