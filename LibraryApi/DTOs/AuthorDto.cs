namespace LibraryApi.DTOs;

public record AuthorDto(int Id, string FirstName, string LastName, string? Bio);
public record CreateUpdateAuthorDto(string FirstName, string LastName, string? Bio);
