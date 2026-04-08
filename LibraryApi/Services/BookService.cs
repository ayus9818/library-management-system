using LibraryApi.Data;
using LibraryApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public class BookService(LibraryContext db) : IBookService
{
    public async Task<IEnumerable<BookDto>> GetAllAsync(string? search = null, int? categoryId = null)
    {
        var query = db.Books
            .Include(b => b.Author)
            .Include(b => b.Category)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(b => b.Title.ToLower().Contains(s) || (b.Description ?? "").ToLower().Contains(s));
        }
        if (categoryId.HasValue)
        {
            query = query.Where(b => b.CategoryId == categoryId);
        }

        return await query
            .OrderBy(b => b.Title)
            .Select(b => new BookDto(
                b.Id, b.Title, b.Description, b.Year,
                b.AuthorId, b.Author != null ? ($"{b.Author.FirstName} {b.Author.LastName}") : string.Empty,
                b.CategoryId, b.Category != null ? b.Category.Name : null))
            .ToListAsync();
    }

    public async Task<BookDto?> GetByIdAsync(int id)
    {
        var b = await db.Books.Include(x => x.Author).Include(x => x.Category).FirstOrDefaultAsync(x => x.Id == id);
        return b is null ? null : new BookDto(b.Id, b.Title, b.Description, b.Year, b.AuthorId,
            b.Author != null ? ($"{b.Author.FirstName} {b.Author.LastName}") : string.Empty,
            b.CategoryId, b.Category?.Name);
    }

    public async Task<BookDto> CreateAsync(CreateUpdateBookDto dto)
    {
        var entity = new LibraryApi.Models.Book
        {
            Title = dto.Title,
            Description = dto.Description,
            Year = dto.Year,
            AuthorId = dto.AuthorId,
            CategoryId = dto.CategoryId
        };
        db.Books.Add(entity);
        await db.SaveChangesAsync();
        return (await GetByIdAsync(entity.Id))!;
    }

    public async Task<BookDto?> UpdateAsync(int id, CreateUpdateBookDto dto)
    {
        var entity = await db.Books.FindAsync(id);
        if (entity is null) return null;
        entity.Title = dto.Title;
        entity.Description = dto.Description;
        entity.Year = dto.Year;
        entity.AuthorId = dto.AuthorId;
        entity.CategoryId = dto.CategoryId;
        await db.SaveChangesAsync();
        return (await GetByIdAsync(entity.Id))!;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await db.Books.FindAsync(id);
        if (entity is null) return false;
        db.Books.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }
}
