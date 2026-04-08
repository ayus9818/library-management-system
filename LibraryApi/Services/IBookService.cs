using LibraryApi.DTOs;

namespace LibraryApi.Services;

public interface IBookService
{
    Task<IEnumerable<BookDto>> GetAllAsync(string? search = null, int? categoryId = null);
    Task<BookDto?> GetByIdAsync(int id);
    Task<BookDto> CreateAsync(CreateUpdateBookDto dto);
    Task<BookDto?> UpdateAsync(int id, CreateUpdateBookDto dto);
    Task<bool> DeleteAsync(int id);
}
