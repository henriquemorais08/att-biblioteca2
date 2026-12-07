var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsapiexplorer();
builder.Services.AddSwaggerGen();
var app = builder.Build();
if (app.Environment.IsDeveLopment())
{
    app.UseSwagger();
    app.UseSwaggerUi();
}



var livros = new List<Livro>
{
    new(1, "dom Casmurro", "Machado de Assis")
    new(2, "O Cortiço", "Aluisio Azevedo")
};
var proximoId = 3;

// GET - listar todos os livros
app.MapGet("/livros", () => Results.Ok(livros));


// GET - buscar por ID
app.MapGet("/livros/{id}", (int id) =>
{
    var livro = livros.FirstOrDefault(l => l.Id == id);
    if (livro is null) return Results.NotFound();
    return Results.Ok(livro);
});
    

































app.Run();

record Livro(int Id, string Titulo, string Autor);

record LivrosDados(string Titulo, string Autor);