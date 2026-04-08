using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class AuthorsControllerHappyFlowTests
{
    private static LibraryContext Ctx()
    {
        var c = new SqliteConnection("DataSource=:memory:");
        c.Open();
        var opt = new DbContextOptionsBuilder<LibraryContext>().UseSqlite(c).Options;
        var ctx = new LibraryContext(opt);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public async Task CRUD_Succeeds()
    {
        using var db = Ctx();
        var ctrl = new AuthorsController(new AuthorService(db));

        // CREATE
        var createdResult = await ctrl.Create(new CreateUpdateAuthorDto("Alice","Writer", "Bio"));
        var created = Assert.IsType<CreatedAtActionResult>(createdResult.Result);
        var dto = Assert.IsType<AuthorDto>(created.Value);

        // GET BY ID (OK)
        var got = await ctrl.GetById(dto.Id);
        Assert.IsType<OkObjectResult>(got.Result);

        // UPDATE (OK)
        var upd = await ctrl.Update(dto.Id, new CreateUpdateAuthorDto("Alice","Updated", "Bio2"));
        Assert.IsType<OkObjectResult>(upd.Result);

        // GET ALL (invoke once to mark controller method covered)
        var all = await ctrl.GetAll(null);
        Assert.IsType<OkObjectResult>(all.Result);

        // DELETE (NoContent)
        var del = await ctrl.Delete(dto.Id);
        Assert.IsType<NoContentResult>(del);
    }
}
