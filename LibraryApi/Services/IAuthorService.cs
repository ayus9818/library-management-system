using LibraryApi.DTOs;

namespace LibraryApi.Services;

public interface IAuthorService
{
    Task<IEnumerable<AuthorDto>> GetAllAsync(string? search = null);
    Task<AuthorDto?> GetByIdAsync(int id);
    Task<AuthorDto> CreateAsync(CreateUpdateAuthorDto dto);
    Task<AuthorDto?> UpdateAsync(int id, CreateUpdateAuthorDto dto);
    Task<bool> DeleteAsync(int id);
}
