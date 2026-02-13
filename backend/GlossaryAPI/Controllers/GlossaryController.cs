using GlossaryAPI.Data;
using GlossaryAPI.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GlossaryAPI.DTOs;

namespace GlossaryAPI.Controllers
{
    [ApiController]
    [Route("api/glossary")]
    public class GlossaryController : ControllerBase
    {
        private readonly GlossaryService _service;
        private readonly DatabaseBroker _broker;

        public GlossaryController(GlossaryService service, DatabaseBroker broker)
        {
            _service = service;
            _broker = broker;
        }

        [HttpGet]
        public async Task<IActionResult> GetPublished()
            => Ok(await _broker.GetPublishedTermsAsync());

        [Authorize]
        [HttpGet("all")]
        public async Task<IActionResult> GetAll()
            => Ok(await _broker.GetTermsByAuthorAsync(User.Identity!.Name!));



        [Authorize]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTermDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = ModelState.Values.First().Errors.First().ErrorMessage });

            if (string.IsNullOrWhiteSpace(dto.Term) || string.IsNullOrWhiteSpace(dto.Definition))
                return BadRequest(new { message = "Term and definition are required." });
          
            var currentUserName = User.Identity!.Name!;
            var created = await _broker.AddTermAsync(dto.Term, dto.Definition, currentUserName);

            return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
        }

        [Authorize]
        [HttpPut("{id}/publish")]
        public async Task<IActionResult> Publish(int id)
        {
            await _service.PublishAsync(id, User.Identity!.Name!);
            return Ok(new { message = "Published successfully" });
        }

        [Authorize]
        [HttpPut("{id}/archive")]
        public async Task<IActionResult> Archive(int id)
        {
            await _service.ArchiveAsync(id, User.Identity!.Name!);
            return Ok(new { message = "Archived successfully" });
        }


        [Authorize]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            
            await _service.DeleteAsync(id, User.Identity!.Name!);
            return Ok(new { message = "Deleted successfully" });
           
        }
    }

}
