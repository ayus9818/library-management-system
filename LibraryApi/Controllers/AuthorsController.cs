using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthorsController(IAuthorService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AuthorDto>>> GetAll([FromQuery] string? search)
        => Ok(await service.GetAllAsync(search));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<AuthorDto>> GetById(int id)
        => (await service.GetByIdAsync(id)) is { } dto ? Ok(dto) : NotFound(new { message = $"Author {id} not found" });

    [HttpPost]
    public async Task<ActionResult<AuthorDto>> Create([FromBody] CreateUpdateAuthorDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<AuthorDto>> Update(int id, [FromBody] CreateUpdateAuthorDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var updated = await service.UpdateAsync(id, dto);
        return updated is null ? NotFound(new { message = $"Author {id} not found" }) : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id) ? NoContent() : NotFound(new { message = $"Author {id} not found" });
}
