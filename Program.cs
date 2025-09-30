using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Model;
using Service;

var builder = WebApplication.CreateBuilder(args);

// Sætter CORS så API'en kan bruges fra andre domæner
var AllowSomeStuff = "_AllowSomeStuff";
builder.Services.AddCors(options =>
{
    options.AddPolicy(name: AllowSomeStuff, builder => {
        builder.AllowAnyOrigin()
               .AllowAnyHeader()
               .AllowAnyMethod();
    });
});

// Tilføj DbContext factory som service.
builder.Services.AddDbContext<PostContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("ContextSQLite")));


// Tilføj DataService så den kan bruges i endpoints
builder.Services.AddScoped<DataService>();

// Dette kode kan bruges til at fjerne "cykler" i JSON objekterne.
/*
builder.Services.Configure<JsonOptions>(options =>
{
    options.SerializerOptions.ReferenceHandler = 
        System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
});
*/

var app = builder.Build();

// Seed data hvis nødvendigt.
using (var scope = app.Services.CreateScope())
{
    var dataService = scope.ServiceProvider.GetRequiredService<DataService>();
    dataService.SeedData(); // Fylder data på, hvis databasen er tom. Ellers ikke.
}

app.UseHttpsRedirection();
app.UseCors(AllowSomeStuff);

// Middlware der kører før hver request. Sætter ContentType for alle responses til "JSON".
app.Use(async (context, next) =>
{
    context.Response.ContentType = "application/json; charset=utf-8";
    await next(context);
});
/*
// DataService fås via "Dependency Injection" (DI)
app.MapGet("/", (DataService service) =>
{
    return new { message = "Hello Board API!" };
});

// ---------- API ENDPOINTS ----------

// Alle boards med deres todos
app.MapGet("/api/boards", (DataService service) =>
{
    return service.GetBoards().Select(b => new { 
        boardId = b.Boardid, 
        title = b.Title, 
        todos = b.Todos.Select(t => new { t.Todoid, t.Title, user = t.user?.Name })
    });
});

// Et bestemt board
app.MapGet("/api/boards/{id}", (DataService service, int id) =>
{
    return service.GetBoard(id);
});

// Alle todos
app.MapGet("/api/todos", (DataService service) =>
{
    return service.GetTodos().Select(t => new {
        todoId = t.Todoid,
        title = t.Title,
        user = t.user != null ? new { t.user.Userid, t.user.Name } : null,
        board = t.Board != null ? new { t.Board.Boardid, t.Board.Title } : null
    });
});

// En bestemt todo
app.MapGet("/api/todos/{id}", (DataService service, int id) =>
{
    return service.GetTodo(id);
});

// Opret et nyt todo på et bestemt board
app.MapPost("/api/todos", (DataService service, NewTodoData data) =>
{
    string result = service.CreateTodoOnBoard(data.Title, data.UserId, data.BoardId);
    return new { message = result };
});

// Alle users
app.MapGet("/api/users", (DataService service) =>
{
    return service.GetUsers().Select(u => new { u.Userid, u.Name });
});

// En bestemt user
app.MapGet("/api/users/{id}", (DataService service, int id) =>
{
    return service.GetUser(id);
});

// Opret nyt board
app.MapPost("/api/boards", (DataService service, NewBoardData data) =>
{
    string result = service.CreateBoard(data.Title);
    return new { message = result };
});
*/
app.Run();

// ---------- RECORD TYPES (til POST requests) ----------
record NewTodoData(string Title, int UserId, int BoardId);
record NewBoardData(string Title);
