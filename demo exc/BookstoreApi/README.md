# Bookstore Notes API

ASP.NET Core Web API targeting .NET 10. It stores bookstore staff notes in `BookstoreDB` through `Microsoft.Data.SqlClient`.

## Setup

1. In SSMS, connect to the same SQL Server instance used by the WinForms app and run `demo exc/demo-exc/SQLQuery1.sql`. This creates `Notes`, the `NotesApiView` view, and a sample note. The script can be run again safely.
2. Install the .NET 10 SDK.
3. Open the solution. NuGet uses the checked-in local source at `../nuget-local` and restores `Microsoft.Data.SqlClient` with its dependencies.
4. If your SQL Server instance is not `.`, edit `ConnectionStrings:Bookstore` in `appsettings.json`.
5. Start the API from the repository root:

   ```powershell
   dotnet run --project "demo exc/BookstoreApi/BookstoreApi.csproj" --urls http://localhost:5000
   ```

   The root URL `http://localhost:5000/` returns a service message.

## Endpoints

| Method | URL | Result |
| --- | --- | --- |
| GET | `/api/notes` | All notes, HTTP 200 |
| GET | `/api/notes/{id}` | One note, HTTP 200 or 404 |
| POST | `/api/notes` | Create a note, HTTP 201 |
| PUT | `/api/notes/{id}` | Update a note, HTTP 200 or 404 |
| DELETE | `/api/notes/{id}` | Delete a note, HTTP 204 or 404 |

POST and PUT JSON body:

```json
{
  "title": "Проверить поставку",
  "content": "Уточнить дату следующего заказа книг.",
  "userLogin": "admin"
}
```

`Title`, `Content`, and `UserLogin` are required. The API validates their maximum lengths, uses SQL parameters, and returns JSON with status 500 if SQL Server is unavailable.

## Postman

Import `postman/Bookstore Notes API.postman_collection.json` from the repository root. The collection includes CRUD requests, status and JSON checks, and a separate 500 check. For the 500 check, stop SQL Server first; start it again before running other requests.
