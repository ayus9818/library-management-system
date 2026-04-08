using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class AuthorsControllerTests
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
    public async Task Can_Create_And_Get_Author()
    {
        using var db = CreateDbContext();
        var service = new AuthorService(db);
        var controller = new AuthorsController(service);

        var createDto = new CreateUpdateAuthorDto("Harper","Lee",null);
        var created = (await controller.Create(createDto)).Result as CreatedAtActionResult;
        Assert.NotNull(created);
        var dto = Assert.IsType<AuthorDto>(created!.Value);

        var got = (await controller.GetById(dto.Id)).Result as OkObjectResult;
        Assert.NotNull(got);
    }
}
