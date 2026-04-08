using LibraryApi.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Data;

public class LibraryContext(DbContextOptions<LibraryContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Author>().HasData(
            new Author { Id = 1, FirstName = "George", LastName = "Orwell", Bio = "English novelist and critic." },
            new Author { Id = 2, FirstName = "Harper", LastName = "Lee", Bio = "American novelist." }
        );

        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Dystopian" },
            new Category { Id = 2, Name = "Classic" }
        );

        modelBuilder.Entity<Book>().HasData(
            new Book { Id = 1, Title = "1984", Description = "Totalitarian dystopia.", Year = 1949, AuthorId = 1, CategoryId = 1 },
            new Book { Id = 2, Title = "Animal Farm", Description = "Political satire.", Year = 1945, AuthorId = 1, CategoryId = 1 },
            new Book { Id = 3, Title = "To Kill a Mockingbird", Description = "Classic of modern American literature.", Year = 1960, AuthorId = 2, CategoryId = 2 }
        );
    }
}
