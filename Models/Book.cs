using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace LibraryConsole.Models;

public class Book
{
    public int Id { get; set; }
    [Required, StringLength(180)]
    public string Title { get; set; } = string.Empty;
    [StringLength(13)]
    public string? Isbn { get; set; }
    [ForeignKey(nameof(Author))]
    public int AuthorId { get; set; }
    public Author? Author { get; set; }
}