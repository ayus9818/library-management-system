using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryApi.Models;

public class Book
{
    public int Id { get; set; }

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    [MaxLength(2000)]
    public string? Description { get; set; }

    [Range(0, 9999)]
    public int Year { get; set; }

    [ForeignKey(nameof(Author))]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }

    public int? CategoryId { get; set; }
    public Category? Category { get; set; }
}
