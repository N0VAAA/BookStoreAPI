using BookStore.Api.Data;
using BookStore.Api.EndPoints;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddValidation();

builder.Services.AddAuthentication().AddJwtBearer();
builder.Services.AddAuthorization();

builder.AddBookStoreDb();

var app = builder.Build();

app.MapBooksEndPoints();
app.MapGenresEndPoints();

app.MigrateDb();

app.Run();
