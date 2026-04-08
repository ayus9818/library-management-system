namespace LibraryApi.DTOs;

public record CreateUpdateBookDto(
    string Title,
    string? Description,
    int Year,
    int AuthorId,
    int? CategoryId);
