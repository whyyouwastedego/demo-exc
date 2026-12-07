using System.Data;
using Microsoft.Data.SqlClient;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("Bookstore")
    ?? throw new InvalidOperationException("Не задана строка подключения ConnectionStrings:Bookstore.");

var app = builder.Build();

app.UseExceptionHandler(errorApp => errorApp.Run(async context =>
{
    context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    await context.Response.WriteAsJsonAsync(new { error = "Не удалось обработать запрос. Проверь подключение к BookstoreDB." });
}));

app.MapGet("/api/notes", async () => Results.Ok(await ReadNotes(connectionString)));
app.MapGet("/api/notes/{id:int}", async (int id) =>
{
    var note = await ReadNote(connectionString, id);
    return note is null ? Results.NotFound(new { error = "Заметка не найдена." }) : Results.Ok(note);
});

app.MapPost("/api/notes", async (NoteInput input) =>
{
    var validationError = Validate(input);
    if (validationError is not null) return Results.BadRequest(new { error = validationError });

    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand(
        "INSERT dbo.Notes (Title, Content, UserLogin) OUTPUT INSERTED.NoteID VALUES (@title, @content, @userLogin);",
        connection);
    AddNoteParameters(command, input);
    var id = Convert.ToInt32(await command.ExecuteScalarAsync());
    var created = await ReadNote(connectionString, id);
    return Results.Created($"/api/notes/{id}", created);
});

app.MapPut("/api/notes/{id:int}", async (int id, NoteInput input) =>
{
    var validationError = Validate(input);
    if (validationError is not null) return Results.BadRequest(new { error = validationError });

    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand(
        "UPDATE dbo.Notes SET Title = @title, Content = @content, UserLogin = @userLogin WHERE NoteID = @id;",
        connection);
    AddNoteParameters(command, input);
    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
    if (await command.ExecuteNonQueryAsync() == 0)
        return Results.NotFound(new { error = "Заметка не найдена." });

    return Results.Ok(await ReadNote(connectionString, id));
});

app.MapDelete("/api/notes/{id:int}", async (int id) =>
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand("DELETE dbo.Notes WHERE NoteID = @id;", connection);
    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
    return await command.ExecuteNonQueryAsync() == 0
        ? Results.NotFound(new { error = "Заметка не найдена." })
        : Results.NoContent();
});

app.MapGet("/", () => Results.Ok(new { service = "Bookstore Notes API", endpoints = "/api/notes" }));
app.Run();

static async Task<List<NoteResponse>> ReadNotes(string connectionString)
{
    var notes = new List<NoteResponse>();
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand(
        "SELECT NoteID, DisplayTitle, Content, UserLogin, CreatedAt, DisplayDate FROM dbo.NotesApiView ORDER BY NoteID;",
        connection);
    await using var reader = await command.ExecuteReaderAsync();
    while (await reader.ReadAsync()) notes.Add(ReadNoteResponse(reader));
    return notes;
}

static async Task<NoteResponse?> ReadNote(string connectionString, int id)
{
    await using var connection = new SqlConnection(connectionString);
    await connection.OpenAsync();
    await using var command = new SqlCommand(
        "SELECT NoteID, DisplayTitle, Content, UserLogin, CreatedAt, DisplayDate FROM dbo.NotesApiView WHERE NoteID = @id;",
        connection);
    command.Parameters.Add("@id", SqlDbType.Int).Value = id;
    await using var reader = await command.ExecuteReaderAsync();
    return await reader.ReadAsync() ? ReadNoteResponse(reader) : null;
}

static NoteResponse ReadNoteResponse(SqlDataReader reader) => new(
    reader.GetInt32(0), reader.GetString(1), reader.GetString(2), reader.GetString(3),
    reader.GetDateTime(4), reader.GetString(5));

static string? Validate(NoteInput input)
{
    if (string.IsNullOrWhiteSpace(input.Title)) return "Поле Title обязательно.";
    if (input.Title.Trim().Length > 150) return "Title не должен быть длиннее 150 символов.";
    if (string.IsNullOrWhiteSpace(input.Content)) return "Поле Content обязательно.";
    if (input.Content.Trim().Length > 2000) return "Content не должен быть длиннее 2000 символов.";
    if (string.IsNullOrWhiteSpace(input.UserLogin)) return "Поле UserLogin обязательно.";
    if (input.UserLogin.Trim().Length > 50) return "UserLogin не должен быть длиннее 50 символов.";
    return null;
}

static void AddNoteParameters(SqlCommand command, NoteInput input)
{
    command.Parameters.Add("@title", SqlDbType.NVarChar, 150).Value = input.Title.Trim();
    command.Parameters.Add("@content", SqlDbType.NVarChar, 2000).Value = input.Content.Trim();
    command.Parameters.Add("@userLogin", SqlDbType.NVarChar, 50).Value = input.UserLogin.Trim();
}

internal sealed record NoteInput(string Title, string Content, string UserLogin);
internal sealed record NoteResponse(int NoteID, string DisplayTitle, string Content, string UserLogin, DateTime CreatedAt, string DisplayDate);
