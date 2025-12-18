using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using VisionBackend.DAL.EFCore;
using VisionBackend.Entities;
using VisionBackend.Entities.DTOs.GroupDTOs;

namespace VisionBackend.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class GroupsController : ControllerBase
    {
        private readonly BackendDbContext _context;
        public GroupsController(BackendDbContext context)
        {
            _context = context;
        }
        [HttpPost]
        public async Task<IActionResult> CreateGroup(CreateGroupDTO createGroupDTO)
        {
            Group group = new Group()
            {
                Name = createGroupDTO.Name,
                Description = createGroupDTO.Description,
            };

            await _context.Groups.AddAsync(group);
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpGet]
        public async Task<ActionResult<GetGroupDTO>> GetAllGroups()
        {

            var result = await _context.Groups.Select(g =>
                new GetGroupDTO { Name = g.Name, Description = g.Description }
            ).ToListAsync();

            return Ok(result);
        }

        [HttpGet]
        public async Task<IActionResult> GetByIdGroup(int id)
        {
            var validGroup = await _context.Groups.FirstOrDefaultAsync(x => x.Id == id);
            if (validGroup == null)
                return NotFound();

            return Ok(validGroup);
        }


        [HttpPut]
        public async Task<IActionResult> UpdateGrroup(int id, UpdateGroupDTO dto)
        {
            Group validgroup = await _context.Groups.FirstOrDefaultAsync(g => g.Id == id);
            if (validgroup == null)
                return NotFound();

            validgroup.Name = dto.Name == null ? validgroup.Name : dto.Name;
            validgroup.Description = dto.Description == null ? validgroup.Description : dto.Description;
            _context.Groups.Update(validgroup);
            await _context.SaveChangesAsync();
            return Ok();
        }
        [HttpDelete]
        public async Task<IActionResult> DeleteGroup(int id)
        {
            var exsistingGroup = await _context.Groups.FirstOrDefaultAsync(g => g.Id == id);
            if (exsistingGroup == null)
                return NotFound();
            _context.Groups.Remove(exsistingGroup);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
