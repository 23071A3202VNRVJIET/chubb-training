using Microsoft.Data.SqlClient;

string connectionString =
    "Server=localhost;Database=LibraryPracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";

Console.WriteLine("=== ADO.NET Library Exercises ===\n");

// 1. Connection & 2. Read all books
using (SqlConnection conn = new SqlConnection(connectionString))
{
    conn.Open();
    Console.WriteLine("1. Connected to LibraryPracticeDB successfully!\n");

    Console.WriteLine("2. All Books:");
    DisplayAllBooks(conn);

    // 3. Filter by category (parameterized query)
    Console.Write("\n3. Enter a category to filter (e.g., Technology, Fiction): ");
    string category = Console.ReadLine() ?? string.Empty;
    using (SqlCommand cmd = new SqlCommand(
        "SELECT Id, Title, Category, AvailableCopies FROM Books WHERE Category = @Category", conn))
    {
        cmd.Parameters.AddWithValue("@Category", category);
        using SqlDataReader reader = cmd.ExecuteReader();
        bool found = false;
        while (reader.Read())
        {
            found = true;
            Console.WriteLine($"   ID: {reader["Id"]} | {reader["Title"]} | {reader["Category"]} | Copies: {reader["AvailableCopies"]}");
        }
        if (!found)
        {
            Console.WriteLine($"   No books found in category '{category}'.");
        }
    }

    // 4. Insert a new book ("Data Structures", "Technology", 5) and capture its generated Id
    Console.WriteLine("\n4. Inserting 'Data Structures'...");
    int newBookId;
    using (SqlCommand cmd = new SqlCommand(
        @"INSERT INTO Books (Title, Category, AvailableCopies)
          OUTPUT INSERTED.Id
          VALUES (@Title, @Category, @Copies);", conn))
    {
        cmd.Parameters.AddWithValue("@Title", "Data Structures");
        cmd.Parameters.AddWithValue("@Category", "Technology");
        cmd.Parameters.AddWithValue("@Copies", 5);
        newBookId = (int)cmd.ExecuteScalar();
        Console.WriteLine($"   Inserted 'Data Structures' with ID: {newBookId}");
    }

    // 5a. Update the newly added book to 7 available copies
    Console.WriteLine("\n5a. Updating 'Data Structures' to 7 available copies...");
    using (SqlCommand cmd = new SqlCommand(
        "UPDATE Books SET AvailableCopies = @Copies WHERE Id = @Id", conn))
    {
        cmd.Parameters.AddWithValue("@Copies", 7);
        cmd.Parameters.AddWithValue("@Id", newBookId);
        int rowsAffected = cmd.ExecuteNonQuery();
        Console.WriteLine($"   Rows updated: {rowsAffected}");
    }

    // 5b. Delete only that newly added book by ID
    Console.WriteLine("\n5b. Deleting 'Data Structures'...");
    using (SqlCommand cmd = new SqlCommand(
        "DELETE FROM Books WHERE Id = @Id", conn))
    {
        cmd.Parameters.AddWithValue("@Id", newBookId);
        int rowsAffected = cmd.ExecuteNonQuery();
        Console.WriteLine($"   Rows deleted: {rowsAffected}");
    }

    // 6. Scalar: Total number of books
    Console.WriteLine("\n6. Total Book Count:");
    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Books", conn))
    {
        int totalBooks = (int)cmd.ExecuteScalar();
        Console.WriteLine($"   Total books in database: {totalBooks}");
    }

    // 7. Transaction: Borrow Book ID 1 with LoanCode L003 and Borrower Anil
    Console.WriteLine("\n7a. Transaction Attempt 1 (should COMMIT):");
    BorrowBook(conn, bookId: 1, loanCode: "L003", borrower: "Anil");
    DisplayBookById(conn, 1);

    Console.WriteLine("\n7b. Transaction Attempt 2 with same LoanCode 'L003' (should ROLLBACK):");
    BorrowBook(conn, bookId: 1, loanCode: "L003", borrower: "Anil");
    DisplayBookById(conn, 1);
}

Console.WriteLine("\nConnection closed. Press any key to exit...");
Console.ReadKey();

static void DisplayAllBooks(SqlConnection conn)
{
    using SqlCommand cmd = new SqlCommand("SELECT Id, Title, Category, AvailableCopies FROM Books", conn);
    using SqlDataReader reader = cmd.ExecuteReader();
    while (reader.Read())
    {
        Console.WriteLine($"   ID: {reader["Id"]} | {reader["Title"]} | {reader["Category"]} | Copies: {reader["AvailableCopies"]}");
    }
}

static void DisplayBookById(SqlConnection conn, int id)
{
    using SqlCommand cmd = new SqlCommand(
        "SELECT Id, Title, AvailableCopies FROM Books WHERE Id = @Id", conn);
    cmd.Parameters.AddWithValue("@Id", id);
    using SqlDataReader reader = cmd.ExecuteReader();
    if (reader.Read())
    {
        Console.WriteLine($"   [Current Stock] ID: {reader["Id"]} | {reader["Title"]} | AvailableCopies: {reader["AvailableCopies"]}");
    }
}

static void BorrowBook(SqlConnection conn, int bookId, string loanCode, string borrower)
{
    using SqlTransaction tx = conn.BeginTransaction();
    try
    {
        // Check available copies
        using (SqlCommand checkCmd = new SqlCommand(
            "SELECT AvailableCopies FROM Books WHERE Id = @BookId", conn, tx))
        {
            checkCmd.Parameters.AddWithValue("@BookId", bookId);
            object? result = checkCmd.ExecuteScalar();
            if (result == null)
            {
                Console.WriteLine($"   Book ID {bookId} not found. Rolling back.");
                tx.Rollback();
                return;
            }

            int copies = (int)result;
            if (copies <= 0)
            {
                Console.WriteLine($"   No copies available for Book ID {bookId}. Rolling back.");
                tx.Rollback();
                return;
            }
        }

        // Reduce stock
        using (SqlCommand updateCmd = new SqlCommand(
            "UPDATE Books SET AvailableCopies = AvailableCopies - 1 WHERE Id = @BookId", conn, tx))
        {
            updateCmd.Parameters.AddWithValue("@BookId", bookId);
            updateCmd.ExecuteNonQuery();
        }

        // Insert loan record (triggers PK violation if LoanCode already exists)
        using (SqlCommand insertCmd = new SqlCommand(
            "INSERT INTO BookLoans (LoanCode, BookId, Borrower) VALUES (@LoanCode, @BookId, @Borrower)", conn, tx))
        {
            insertCmd.Parameters.AddWithValue("@LoanCode", loanCode);
            insertCmd.Parameters.AddWithValue("@BookId", bookId);
            insertCmd.Parameters.AddWithValue("@Borrower", borrower);
            insertCmd.ExecuteNonQuery();
        }

        tx.Commit();
        Console.WriteLine($"   SUCCESS: Loan '{loanCode}' recorded for '{borrower}' and stock reduced.");
    }
    catch (SqlException ex)
    {
        tx.Rollback();
        Console.WriteLine($"   ERROR ({ex.Number}): {ex.Message}");
        Console.WriteLine("   Transaction rolled back. Stock remains unchanged.");
    }
}