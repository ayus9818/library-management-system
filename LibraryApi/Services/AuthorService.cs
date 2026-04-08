using LibraryApi.Data;
using LibraryApi.DTOs;
using Microsoft.EntityFrameworkCore;

namespace LibraryApi.Services;

public class AuthorService(LibraryContext db) : IAuthorService
{
    public async Task<IEnumerable<AuthorDto>> GetAllAsync(string? search = null)
    {
        var query = db.Authors.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            var s = search.Trim().ToLower();
            query = query.Where(a => a.FirstName.ToLower().Contains(s) || a.LastName.ToLower().Contains(s));
        }
        return await query
            .OrderBy(a => a.LastName).ThenBy(a => a.FirstName)
            .Select(a => new AuthorDto(a.Id, a.FirstName, a.LastName, a.Bio))
            .ToListAsync();
    }

    public async Task<AuthorDto?> GetByIdAsync(int id)
    {
        var a = await db.Authors.FindAsync(id);
        return a is null ? null : new AuthorDto(a.Id, a.FirstName, a.LastName, a.Bio);
    }

    public async Task<AuthorDto> CreateAsync(CreateUpdateAuthorDto dto)
    {
        var entity = new LibraryApi.Models.Author { FirstName = dto.FirstName, LastName = dto.LastName, Bio = dto.Bio };
        db.Authors.Add(entity);
        await db.SaveChangesAsync();
        return new AuthorDto(entity.Id, entity.FirstName, entity.LastName, entity.Bio);
    }

    public async Task<AuthorDto?> UpdateAsync(int id, CreateUpdateAuthorDto dto)
    {
        var entity = await db.Authors.FindAsync(id);
        if (entity is null) return null;
        entity.FirstName = dto.FirstName;
        entity.LastName = dto.LastName;
        entity.Bio = dto.Bio;
        await db.SaveChangesAsync();
        return new AuthorDto(entity.Id, entity.FirstName, entity.LastName, entity.Bio);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await db.Authors.FindAsync(id);
        if (entity is null) return false;
        db.Authors.Remove(entity);
        await db.SaveChangesAsync();
        return true;
    }
}
