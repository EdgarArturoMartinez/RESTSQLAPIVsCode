using Microsoft.AspNetCore.Mvc;
using RESTSQLAPIVsCode.Models;
using RESTSQLAPIVsCode.Repositories;

namespace RESTSQLAPIVsCode.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RESTSQLAPIVsCodeController : ControllerBase
    {
        private readonly IRESTSQLAPIVsCodeRepository _repo;
        public RESTSQLAPIVsCodeController(IRESTSQLAPIVsCodeRepository repo) => _repo = repo;

        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _repo.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _repo.GetByIdAsync(id);
            return item is null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] RESTSQLAPIVsCodeItem item)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var created = await _repo.CreateAsync(item);
            return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] RESTSQLAPIVsCodeItem item)
        {
            if (id != item.Id) return BadRequest("Id mismatch");
            var exists = await _repo.GetByIdAsync(id);
            if (exists is null) return NotFound();
            await _repo.UpdateAsync(item);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _repo.GetByIdAsync(id);
            if (exists is null) return NotFound();
            await _repo.DeleteAsync(id);
            return NoContent();
        }
    }
}