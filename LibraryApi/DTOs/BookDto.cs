namespace LibraryApi.DTOs;

public record BookDto(
    int Id,
    string Title,
    string? Description,
    int Year,
    int AuthorId,
    string AuthorName,
    int? CategoryId,
    string? CategoryName);
