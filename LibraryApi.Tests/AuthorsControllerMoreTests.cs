using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class AuthorsControllerMoreTests
{
    private static LibraryContext CreateDbContext()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(conn)
            .Options;
        var ctx = new LibraryContext(options);
        ctx.Database.EnsureCreated();
        return ctx;
    }

    [Fact]
    public async Task GetById_NotFound_Returns404()
    {
        using var db = CreateDbContext();
        var controller = new AuthorsController(new AuthorService(db));
        var res = await controller.GetById(9999);
        Assert.IsType<NotFoundObjectResult>(res.Result);
    }

    [Fact]
    public async Task Update_NotFound_Returns404()
    {
        using var db = CreateDbContext();
        var controller = new AuthorsController(new AuthorService(db));
        var dto = new CreateUpdateAuthorDto("A","B",null);
        var res = await controller.Update(9999, dto);
        Assert.IsType<NotFoundObjectResult>(res.Result);
    }

    [Fact]
    public async Task Delete_NotFound_Returns404()
    {
        using var db = CreateDbContext();
        var controller = new AuthorsController(new AuthorService(db));
        var res = await controller.Delete(9999);
        Assert.IsType<NotFoundObjectResult>(res);
    }

    [Fact]
    public async Task Create_InvalidModelState_ReturnsValidationProblem()
    {
        using var db = CreateDbContext();
        var controller = new AuthorsController(new AuthorService(db));
        controller.ModelState.AddModelError("FirstName", "Required");
        var dto = new CreateUpdateAuthorDto("", "Last", null);
        var res = await controller.Create(dto);

        var obj = Assert.IsType<ObjectResult>(res.Result);
        var vpd = Assert.IsAssignableFrom<ValidationProblemDetails>(obj.Value);
        Assert.True(vpd.Errors.ContainsKey("FirstName"));
    }
}
