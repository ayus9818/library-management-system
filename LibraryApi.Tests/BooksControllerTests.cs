using LibraryApi.Controllers;
using LibraryApi.Data;
using LibraryApi.DTOs;
using LibraryApi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Tests;

public class BooksControllerTests
{
    private static LibraryContext CreateDbContext()
    {
        var conn = new SqliteConnection("DataSource=:memory:");
        conn.Open();
        var options = new DbContextOptionsBuilder<LibraryContext>()
            .UseSqlite(conn)
            .Options;
        var ctx = new LibraryContext(options);
        ctx.Database.EnsureCreated(); // applies schema and HasData seeding
        return ctx;
    }

    [Fact]
    public async Task CRUD_Flow_Works()
    {
        using var db = CreateDbContext();

        // Use a seeded author if available; otherwise create one (no explicit Id).
        if (!db.Authors.Any())
        {
            db.Authors.Add(new LibraryApi.Models.Author { FirstName = "Test", LastName = "Author" });
            await db.SaveChangesAsync();
        }
        var authorId = db.Authors.Select(a => a.Id).First();

        var service = new BookService(db);
        var controller = new BooksController(service);

        // CREATE
        var createDto = new CreateUpdateBookDto("Title A", "Desc", 2000, authorId, null);
        var created = (await controller.Create(createDto)).Result as CreatedAtActionResult;
        Assert.NotNull(created);
        var createdDto = Assert.IsType<BookDto>(created!.Value);

        // READ
        var got = (await controller.GetById(createdDto.Id)).Result as OkObjectResult;
        Assert.NotNull(got);

        // UPDATE
        var updateDto = new CreateUpdateBookDto("Title B", "Desc2", 2001, authorId, null);
        var updated = (await controller.Update(createdDto.Id, updateDto)).Result as OkObjectResult;
        Assert.NotNull(updated);

        // DELETE
        var del = await controller.Delete(createdDto.Id);
        Assert.IsType<NoContentResult>(del);
    }
}
