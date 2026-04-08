using LibraryApi.Controllers;
using LibraryApi.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class CategoriesControllerTests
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
    public async Task GetAll_ReturnsOk()
    {
        using var db = Ctx();
        var ctrl = new CategoriesController(db);
        var res = await ctrl.GetAll();
        Assert.IsType<OkObjectResult>(res.Result);
    }
}
