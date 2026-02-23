using Bookstore.Api.Data;
using BookStore.Api.Dtos;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.EndPoints;

public static class GenresEndPoints
{
    public static void MapGenresEndPoints(this WebApplication app)
    {
        var group = app.MapGroup("/genres");

        //GET /genres
        group.MapGet("/", async (BookStoreContext dbContext) =>
        await dbContext.Genres.Select(genre => new GenreDto(
               genre.Id,
               genre.Name
        )).AsNoTracking()
        .ToListAsync()
        );
    }
}