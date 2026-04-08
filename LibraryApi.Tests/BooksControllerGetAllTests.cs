using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class BooksControllerGetAllTests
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
    public async Task GetAll_WithAndWithoutFilters_ReturnsOk()
    {
        using var db = Ctx();
        var ctrl = new BooksController(new BookService(db));

        var ok1 = await ctrl.GetAll(null, null);
        Assert.IsType<OkObjectResult>(ok1.Result);

        var ok2 = await ctrl.GetAll("1984", null);
        Assert.IsType<OkObjectResult>(ok2.Result);

        var ok3 = await ctrl.GetAll(null, 1);
        Assert.IsType<OkObjectResult>(ok3.Result);
    }
}
