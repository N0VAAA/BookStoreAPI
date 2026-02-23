using BookStore.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Bookstore.Api.Data;

public class BookStoreContext(DbContextOptions<BookStoreContext> options) : DbContext(options)
{
    public DbSet<Book> Books => Set<Book>();

    public DbSet<Genre> Genres => Set<Genre>();
}