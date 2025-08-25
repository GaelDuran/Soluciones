using System.Runtime.InteropServices.JavaScript;
using BooksProject.API.Entities;
using BooksProjects.Models.Linq;
using BooksProjects.Models.MockData;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();
 
// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();

 // Minimal APIs

var books = app.MapGroup("/books").WithTags("Books");

// Lista de 20 libros y que fltree por nombre del libro, nombre del autor y un intervalo de años
books.MapGet("/", (int minYear, int maxYear, string title, string author) =>
    {
        // VALIDACIONES
        // 1. Que title y authoe no vengan con espacio en blanco
        if (string.IsNullOrWhiteSpace(title) || string.IsNullOrWhiteSpace(author))
        {
            // 400 Bad Request
            return Results.BadRequest();
        }
        // LINQ
        var books = new List<Book>()
        {
            new Book(id: 1, title: "El misterio del bosque", author: "Carlos Méndez", year: 2025),
            new Book(id: 2, title: "La sombra perdida", author: "Lucía Torres", year: 1990),
            new Book(id: 3, title: "Caminos de fuego", author: "Andrés Salazar", year: 1998),
            new Book(id: 4, title: "Viento del norte", author: "Marina López", year: 1997),
            new Book(id: 5, title: "El guardián de la luna", author: "Sofía Ramírez", year: 2004),
            new Book(id: 6, title: "Secretos en la niebla", author: "Javier Ortega", year: 2010),
            new Book(id: 7, title: "La última carta", author: "Paula Ríos", year: 2015),
            new Book(id: 8, title: "Puente de cristal", author: "Miguel Herrera", year: 2020),
            new Book(id: 9, title: "El eco del silencio", author: "Valeria Cruz", year: 2022),
            new Book(id: 10, title: "Sombras en el agua", author: "Diego Paredes", year: 2023),
            new Book(id: 11, title: "La promesa olvidada", author: "Natalia Guzmán", year: 2021),
            new Book(id: 12, title: "Río de esperanza", author: "Fernando Ruiz", year: 2019),
            new Book(id: 13, title: "El viajero inmóvil", author: "Gabriela Soto", year: 2018),
            new Book(id: 14, title: "Círculo de cenizas", author: "Raúl Castillo", year: 2017),
            new Book(id: 15, title: "La casa de los susurros", author: "Elena Vargas", year: 2016),
            new Book(id: 16, title: "Luz entre sombras", author: "Tomás Peña", year: 2014),
            new Book(id: 17, title: "El jardín secreto", author: "Patricia León", year: 2013),
            new Book(id: 18, title: "Tiempo de dragones", author: "Héctor Molina", year: 2012),
            new Book(id: 19, title: "La isla prohibida", author: "Marta Ibáñez", year: 2011),
            new Book(id: 20, title: "El último amanecer", author: "Iván Serrano", year: 2009),
        };
        var filteredBooks = books
            .Where(book => book.Year >= minYear && book.Year <= maxYear)
            .Where(book => book.Title.Contains(title))
            .Where(book => book.Author.Contains(author))
            .ToList();
        return Results.Ok(filteredBooks);
    })
    .WithName("GetBooks")
    .WithSummary("Este endpoint trae los libros por año");

books.MapGet("/booksByName", (string name) =>
    {
        var books = new List<Book>()
        {
            new Book(id: 1, title: "Book 1", author: "John Doe", year: 2025),
            new Book(id: 2, title: "Book 2", author: "Jane Doe", year: 1990),
            new Book(id: 3, title: "Book 3", author: "Jim John Doe", year: 1998),
            new Book(id: 4, title: "Book 4", author: "Jack John Doe", year: 1997),
            new Book(id: 5, title: "Book 5", author: "Johnny Doe", year: 2004),
        };
        // SELECT * FROM books WHERE Author LIKE '%John%'
        var filteredBooks = books
            .Where(book => book.Author.Contains(name))
            .ToList();
        return Results.Ok(filteredBooks);
});

books.MapGet("/{id}", (int id) =>
{
    var books = new List<Book>()
    {
        new Book(id: 1, title: "Book 1", author: "John Doe", year: 2025),
        new Book(id: 2, title: "Book 2", author: "Jane Doe", year: 1990),
        new Book(id: 3, title: "Book 3", author: "Jim John Doe", year: 1998),
        new Book(id: 4, title: "Book 4", author: "Jack John Doe", year: 1997),
        new Book(id: 5, title: "Book 5", author: "Johnny Doe", year: 2004),
    };
    // SELECT * FROM books WHERE Id = 1
    // var book = books
    //     .Where(book => book.Id == id)
    //     .FirstOrDefault();

    var book = books
        .FirstOrDefault(book => book.Id == id);

    if (book is null)
    {
        return Results.NotFound();
    }
    return Results.Ok(book);

});

var pets = app.MapGroup("/pets").WithTags("Pets");

pets.MapGet("/", () =>
{
    var petData = PetData.GetPets();
    var areBigCatsInList = Any.AreThereAnyBigCats(petData);
    return Results.Ok(areBigCatsInList);
});


app.Run();