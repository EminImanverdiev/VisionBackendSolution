using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using VisionBackend.DAL.EFCore;
using VisionBackend.Entities;
using VisionBackend.Entities.DTOs.StudentDTOs;

namespace VisionBackend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StudentsController : ControllerBase
    {
        private readonly BackendDbContext _context;

   
        [HttpGet]
        public async Task<IActionResult> GetStudents()
        {
            var result =await _context.Students.ToListAsync();
            return StatusCode((int)HttpStatusCode.OK,result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateStudent(CreateStudentDto dto)
        {
            Student student = new Student
            {
                Name=dto.Name,
                Surname=dto.Surname,
                Age=dto.Age
            };
          await  _context.Students.AddAsync(student);
            await  _context.SaveChangesAsync();
                return NoContent();
        }

        [HttpPut]

        public async Task<IActionResult> UpdateStudent(int id,UpdateStudentDto dto)
        {
            Student validstudent = await _context.Students.FirstOrDefaultAsync(s=>s.Id==id);
            validstudent.Name = dto.Name!=null? dto.Name: validstudent.Name;
            validstudent.Surname = dto.Surname;
            validstudent.Age = dto.Age;
              _context.Students.Update(validstudent);
            await _context.SaveChangesAsync();
            return NoContent();

        }
        [HttpDelete]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            Student deletedstudend = await _context.Students.FirstOrDefaultAsync(s=>s.Id==id);
            _context.Students.Remove(deletedstudend);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<GetStudentDto>> GetStudentById(int id)
        {
            var student = await _context.Students
                .AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == id);

            var dto = new GetStudentDto
            {
                Name = student.Name,
                Surname = student.Surname
            };

            return StatusCode((int)HttpStatusCode.Accepted,dto);
        }

    }
}
