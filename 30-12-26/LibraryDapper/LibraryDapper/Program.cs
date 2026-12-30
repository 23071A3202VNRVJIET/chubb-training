using Dapper;
using LibraryDapper;
using Microsoft.Data.SqlClient;

string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

Console.WriteLine("=== Dapper Library Exercises ===\n");

// 1-4: Synchronous Operations
using (SqlConnection conn = new SqlConnection(connectionString))
{
    conn.Open();

    // 1. Object mapping: Retrieve all books
    Console.WriteLine("1. All Books (Query<Book>):");
    IEnumerable<Book> books = conn.Query<Book>(
        "SELECT Id, Title, Category, AvailableCopies FROM Books");
    foreach (var b in books)
    {
        Console.WriteLine($"   ID: {b.Id} | {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
    }

    // 2. Read by ID
    Console.Write("\n2. Enter a Book ID to look up: ");
    if (int.TryParse(Console.ReadLine(), out int searchId))
    {
        Book? book = conn.QueryFirstOrDefault<Book>(
            "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Id = @Id",
            new { Id = searchId });

        if (book != null)
        {
            Console.WriteLine($"   Found -> ID: {book.Id} | {book.Title} | {book.Category} | Copies: {book.AvailableCopies}");
        }
        else
        {
            Console.WriteLine($"   No book exists with ID {searchId}.");
        }
    }
    else
    {
        Console.WriteLine("   Invalid ID entered.");
    }

    // 3a. Insert "Computer Networks" (Technology, 4)
    Console.WriteLine("\n3a. Inserting 'Computer Networks'...");
    int insertedId = conn.ExecuteScalar<int>(
        @"INSERT INTO Books (Title, Category, AvailableCopies)
          OUTPUT INSERTED.Id
          VALUES (@Title, @Category, @AvailableCopies);",
        new { Title = "Computer Networks", Category = "Technology", AvailableCopies = 4 });
    Console.WriteLine($"   Inserted with ID: {insertedId}");

    // 3b. Update its available copies to 9
    Console.WriteLine("3b. Updating 'Computer Networks' to 9 available copies...");
    int updatedRows = conn.Execute(
        "UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id",
        new { Copies = 9, Id = insertedId });
    Console.WriteLine($"   Rows updated: {updatedRows}");

    // 4. Delete the newly added book by ID
    Console.WriteLine("\n4. Deleting 'Computer Networks'...");
    int deletedRows = conn.Execute(
        "DELETE FROM Books WHERE Id = @Id",
        new { Id = insertedId });
    Console.WriteLine($"   Rows deleted: {deletedRows} (verify in SSMS that ID {insertedId} is gone).");
}

// 5. Asynchronous Operations
Console.WriteLine("\n5. Async Operations (OpenAsync, QueryAsync, ExecuteAsync):");
await using (SqlConnection asyncConn = new SqlConnection(connectionString))
{
    await asyncConn.OpenAsync();

    // Add "Nature Guide" (Science, 3) using ExecuteAsync
    int rowsAdded = await asyncConn.ExecuteAsync(
        @"INSERT INTO Books (Title, Category, AvailableCopies)
          VALUES (@Title, @Category, @AvailableCopies);",
        new { Title = "Nature Guide", Category = "Science", AvailableCopies = 3 });
    Console.WriteLine($"   Added 'Nature Guide' (rows affected: {rowsAdded}).");

    // Display all books using QueryAsync<Book>
    IEnumerable<Book> updatedBooks = await asyncConn.QueryAsync<Book>(
        "SELECT Id, Title, Category, AvailableCopies FROM Books");
    Console.WriteLine("\n   Updated Book List:");
    foreach (var b in updatedBooks)
    {
        Console.WriteLine($"   ID: {b.Id} | {b.Title} | {b.Category} | Copies: {b.AvailableCopies}");
    }
}

Console.WriteLine("\nDone! Press any key to exit...");
Console.ReadKey();