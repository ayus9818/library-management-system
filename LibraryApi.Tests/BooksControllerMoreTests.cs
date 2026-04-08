using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class BooksControllerMoreTests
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
        var controller = new BooksController(new BookService(db));
        var res = await controller.GetById(9999);
        Assert.IsType<NotFoundObjectResult>(res.Result);
    }

    [Fact]
    public async Task Update_NotFound_Returns404()
    {
        using var db = CreateDbContext();
        var authorId = db.Authors.Select(a => a.Id).First();
        var controller = new BooksController(new BookService(db));
        var dto = new CreateUpdateBookDto("T", "D", 2000, authorId, null);
        var res = await controller.Update(9999, dto);
        Assert.IsType<NotFoundObjectResult>(res.Result);
    }

    [Fact]
    public async Task Delete_NotFound_Returns404()
    {
        using var db = CreateDbContext();
        var controller = new BooksController(new BookService(db));
        var res = await controller.Delete(9999);
        Assert.IsType<NotFoundObjectResult>(res);
    }

    [Fact]
    public async Task Create_InvalidModelState_ReturnsValidationProblem()
    {
        using var db = CreateDbContext();
        var authorId = db.Authors.Select(a => a.Id).First();
        var controller = new BooksController(new BookService(db));
        controller.ModelState.AddModelError("Title", "Required");

        var dto = new CreateUpdateBookDto("", "D", 2000, authorId, null);
        var res = await controller.Create(dto);

        var obj = Assert.IsType<ObjectResult>(res.Result);
        var vpd = Assert.IsAssignableFrom<ValidationProblemDetails>(obj.Value);
        Assert.True(vpd.Errors.ContainsKey("Title"));
    }
}
