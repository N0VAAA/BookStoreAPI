using Bookstore.Api.Data;
using BookStore.Api.Dtos;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.EndPoints;

public static class BooksEndPoints
{
    const string GetBookEndPointName = "GetBook";

    public static void MapBooksEndPoints(this WebApplication app)
    {

        var group = app.MapGroup("/books");
        //GET /books
        group.MapGet("/", async (BookStoreContext dbContext) =>
         await dbContext.Books.Include(book => book.Genre).Select(book => new BookSummaryDto(
                book.Id,
                book.Name,
                book.Author,
                book.Genre!.Name,
                book.Price,
                book.ReleaseDate
         )).AsNoTracking()
         .ToListAsync()
         );

        //GET /books/1
        group.MapGet("/{id}", async (int id, BookStoreContext dbContext) =>
        {
            var book = await dbContext.Books.FindAsync(id);

            return book is null ? Results.NotFound() : Results.Ok(
                new BookDetailsDto(
                    book.Id,
                    book.Name,
                    book.Author,
                    book.GenreId,
                    book.Price,
                    book.ReleaseDate
                )
            );
        })
        .WithName(GetBookEndPointName);

        //POST /books
        group.MapPost("/", async (CreateBookDto newBook, BookStoreContext dbContext) =>
        {
            var genreExists = await dbContext.Genres.AnyAsync(g => g.Id == newBook.GenreId);
            if (!genreExists)
                return Results.BadRequest(new { error = $"GenreId {newBook.GenreId} does not exist." });


            Book book = new()
            {
                Name = newBook.Name,
                Author = newBook.Author,
                GenreId = newBook.GenreId,
                Price = newBook.Price,
                ReleaseDate = newBook.ReleaseDate
            };

            dbContext.Books.Add(book);
            await dbContext.SaveChangesAsync();

            BookDetailsDto bookDto = new(
                book.Id,
                book.Name,
                book.Author,
                book.GenreId,
                book.Price,
                book.ReleaseDate
            );

            return Results.CreatedAtRoute(GetBookEndPointName, new { id = bookDto.Id }, bookDto);
        })
        .RequireAuthorization(policy =>
            policy.RequireRole("admin")
         );

        //PUT /books/1
        group.MapPut("/{id}", async (int id, UpdateBookDto updatedBook, BookStoreContext dbContext) =>
        {
            var existingBook = await dbContext.Books.FindAsync(id);

            if (existingBook is null)
            {
                return Results.NotFound();
            }

            existingBook.Name = updatedBook.Name;
            existingBook.Author = updatedBook.Author;
            existingBook.GenreId = updatedBook.GenreId;
            existingBook.Price = updatedBook.Price;
            existingBook.ReleaseDate = updatedBook.ReleaseDate;

            await dbContext.SaveChangesAsync();

            return Results.NoContent();
        })
        .RequireAuthorization(policy =>
            policy.RequireRole("admin")
         );


        //DELETE /books/1
        group.MapDelete("/{id}", async (int id, BookStoreContext dbContext) =>
        {
            var deleted = await dbContext.Books.Where(book => book.Id == id).ExecuteDeleteAsync();

            return deleted == 0 ? Results.NotFound() : Results.NoContent();

        })
        .RequireAuthorization(policy =>
            policy.RequireRole("admin")
         );
    }

}