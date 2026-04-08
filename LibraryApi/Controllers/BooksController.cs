using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;

namespace LibraryApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController(IBookService service) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BookDto>>> GetAll([FromQuery] string? search, [FromQuery] int? categoryId)
        => Ok(await service.GetAllAsync(search, categoryId));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<BookDto>> GetById(int id)
        => (await service.GetByIdAsync(id)) is { } dto ? Ok(dto) : NotFound(new { message = $"Book {id} not found" });

    [HttpPost]
    public async Task<ActionResult<BookDto>> Create([FromBody] CreateUpdateBookDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var created = await service.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<BookDto>> Update(int id, [FromBody] CreateUpdateBookDto dto)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);
        var updated = await service.UpdateAsync(id, dto);
        return updated is null ? NotFound(new { message = $"Book {id} not found" }) : Ok(updated);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
        => await service.DeleteAsync(id) ? NoContent() : NotFound(new { message = $"Book {id} not found" });
}
