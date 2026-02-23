using System.ComponentModel.DataAnnotations;

namespace BookStore.Api.Dtos;

public record class UpdateBookDto
(
    [Required][StringLength(50, MinimumLength = 2)] string Name,
    [Required][MaxLength(50)] string Author,
    [Range(1, 50)] int GenreId,
    [Range(1, 100)] decimal Price,
    DateOnly ReleaseDate
);
