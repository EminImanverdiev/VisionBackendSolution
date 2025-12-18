using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using VisionBackend.DAL.EFCore;
using VisionBackend.Entities;
using VisionBackend.Entities.DTOs.TeacherDTOs;

namespace VisionBackend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class TeachersController : ControllerBase
    {
        private readonly BackendDbContext _context;
        public TeachersController(BackendDbContext context)
        {
            _context = context;
        }


        [HttpGet]
        public async Task<IActionResult> GetTeachers()
        {
            var teachers = await _context.Teachers.ToListAsync();
            return StatusCode((int)HttpStatusCode.OK, teachers);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTeacherById(int id)
        {
            Teacher teacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
            if(teacher == null)
            {
                return StatusCode((int)HttpStatusCode.NotFound, $"Teacher with id {id} not found.");
            }

            return StatusCode((int)HttpStatusCode.OK, teacher);
        }

        [HttpPost]

        public async Task<IActionResult> CreateTeacher(CreateTeacherDto dto)
        {
            Teacher teacher = new Teacher
            {
                Name = dto.Name,
                Surname = dto.Surname,
                Subject = dto.Subject,
                Created = DateTime.UtcNow
            };
            await _context.Teachers.AddAsync(teacher);
            await _context.SaveChangesAsync();
            return NoContent();

        }
        [HttpPut]
        public async Task<IActionResult> UpdateTeacher(int id, UpdateTeacherDto dto) 
        {
            Teacher validteacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
            if (validteacher == null) 
            {
                return NotFound("Tapilmadi");
            }
            validteacher.Name = dto.Name==null?validteacher.Name:dto.Name;
            validteacher.Surname = dto.Surname==null? validteacher.Surname:dto.Surname;
            validteacher.Subject = dto.Subject==null?validteacher.Subject:dto.Subject;
            validteacher.Updated = DateTime.UtcNow;
            _context.Teachers.Update(validteacher);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            Teacher validteacher = await _context.Teachers.FirstOrDefaultAsync(t => t.Id == id);
            if (validteacher==null)
            { 
                return NotFound();
            }
             _context.Teachers.Remove(validteacher);
            await _context.SaveChangesAsync();
            return Ok("Silindi");
        }


    }
}
