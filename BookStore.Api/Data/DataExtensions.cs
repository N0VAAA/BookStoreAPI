using System;
using Bookstore.Api.Data;
using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Api.Data;

public static class DataExtensions
{
    public static void MigrateDb(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<BookStoreContext>();
        dbContext.Database.Migrate();
    }

    public static void AddBookStoreDb(this WebApplicationBuilder builder)
    {
        var connectionString = builder.Configuration.GetConnectionString("BookStore");
        builder.Services.AddSqlite<BookStoreContext>(
            connectionString,
            optionsAction: options => options.UseSeeding((context, _) =>
            {
                if (!context.Set<Genre>().Any())
                {
                    context.Set<Genre>().AddRange(
                        new Genre { Name = "ScienceFiction" },
                        new Genre { Name = "Dystopian" },
                        new Genre { Name = "Fantasy" },
                        new Genre { Name = "Thriller" },
                        new Genre { Name = "Classic" },
                        new Genre { Name = "SelfDevelopment" }
                    );

                    context.SaveChanges();
                }

                if (!context.Set<Book>().Any())
                {
                    var genreIdByName = context.Set<Genre>()
                        .ToDictionary(g => g.Name, g => g.Id);

                    context.Set<Book>().AddRange(
                        new Book
                        {
                            Name = "Dune",
                            Author = "Frank Herbert",
                            GenreId = genreIdByName["ScienceFiction"],
                            Price = 14.99m,
                            ReleaseDate = new DateOnly(1965, 8, 1)
                        },
                        new Book
                        {
                            Name = "1984",
                            Author = "George Orwell",
                            GenreId = genreIdByName["Dystopian"],
                            Price = 9.99m,
                            ReleaseDate = new DateOnly(1949, 6, 8)
                        },
                        new Book
                        {
                            Name = "The Lord of the Rings: The Fellowship of the Ring",
                            Author = "J.R.R. Tolkien",
                            GenreId = genreIdByName["Fantasy"],
                            Price = 12.99m,
                            ReleaseDate = new DateOnly(1954, 7, 29)
                        },
                        new Book
                        {
                            Name = "The Da Vinci Code",
                            Author = "Dan Brown",
                            GenreId = genreIdByName["Thriller"],
                            Price = 9.49m,
                            ReleaseDate = new DateOnly(2003, 3, 18)
                        },
                        new Book
                        {
                            Name = "Les Misérables",
                            Author = "Victor Hugo",
                            GenreId = genreIdByName["Classic"],
                            Price = 13.99m,
                            ReleaseDate = new DateOnly(1862, 1, 1)
                        },
                        new Book
                        {
                            Name = "Atomic Habits",
                            Author = "James Clear",
                            GenreId = genreIdByName["SelfDevelopment"],
                            Price = 16.99m,
                            ReleaseDate = new DateOnly(2018, 10, 16)
                        }
                    );

                    context.SaveChanges();
                }

            })
        );
    }
}
