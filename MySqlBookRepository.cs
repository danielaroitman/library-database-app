using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace Assignment1
{
    internal class MySqlBookRepository : IBookRepository
    {
        // Connection string containing server location, database name, and credentials
        // Set LIBRARY_DB_CONNECTION on your machine so the password never lives in the code
        private readonly string _connectionString =
            Environment.GetEnvironmentVariable("LIBRARY_DB_CONNECTION")
            ?? "server=localhost;port=3306;database=library_db;user=root;password=";

        // Adds a new book to the database using parameterized queries to prevent SQL injection.
        public bool Add(Book book)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString)) 
                {
                    connection.Open();
                    string sql = "INSERT INTO books (id, title, author, type, pages, available_copies, file_size_mb, format, duration_minutes, narrator) " +
                                 "VALUES (@id, @title, @author, @type, @pages, @copies, @fileSize, @format, @duration, @narrator)";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        // Common parameters for all book types
                        command.Parameters.AddWithValue("@id", book.Id);
                        command.Parameters.AddWithValue("@title", book.Title);
                        command.Parameters.AddWithValue("@author", book.Author);

                        // Handle subclass specific fields using pattern matching
                        if (book is PhysicalBook pb)
                        {
                            command.Parameters.AddWithValue("@type", "PHYSICAL");
                            command.Parameters.AddWithValue("@pages", pb.Pages);
                            command.Parameters.AddWithValue("@copies", pb.AvailableCopies);
                            command.Parameters.AddWithValue("@fileSize", DBNull.Value);
                            command.Parameters.AddWithValue("@format", DBNull.Value);
                            command.Parameters.AddWithValue("@duration", DBNull.Value);
                            command.Parameters.AddWithValue("@narrator", DBNull.Value);
                        }
                        else if (book is DigitalBook db)
                        {
                            command.Parameters.AddWithValue("@type", "DIGITAL");
                            command.Parameters.AddWithValue("@pages", DBNull.Value);
                            command.Parameters.AddWithValue("@copies", DBNull.Value);
                            command.Parameters.AddWithValue("@fileSize", db.FileSizeMB);
                            command.Parameters.AddWithValue("@format", db.Format);
                            command.Parameters.AddWithValue("@duration", DBNull.Value);
                            command.Parameters.AddWithValue("@narrator", DBNull.Value);
                        }
                        else if (book is AudioBook ab)
                        {
                            command.Parameters.AddWithValue("@type", "AUDIO");
                            command.Parameters.AddWithValue("@pages", DBNull.Value);
                            command.Parameters.AddWithValue("@copies", DBNull.Value);
                            command.Parameters.AddWithValue("@fileSize", DBNull.Value);
                            command.Parameters.AddWithValue("@format", DBNull.Value);
                            command.Parameters.AddWithValue("@duration", ab.DurationMinutes);
                            command.Parameters.AddWithValue("@narrator", ab.Narrator);
                        }

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException) 
            {
                // Print error message on database failure
                Console.WriteLine("Database error occurred. Operation failed."); 
                return false;
            }
        }

        // Retrieves a book by its ID and reconstructs the appropriate subclass object.
        public Book? GetById(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM books WHERE id = @id";

                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        using (var reader = command.ExecuteReader())
                        {
                            // If book found
                            if (reader.Read())
                            {
                                string type = reader.GetString("type");
                                string title = reader.GetString("title");
                                string author = reader.GetString("author");

                                // Map database record to the correct object type (Runtime Polymorphism)
                                if (type == "PHYSICAL")
                                {
                                    return new PhysicalBook(id, title, author,
                                        reader.GetInt32("pages"),
                                        reader.GetInt32("available_copies"));
                                }
                                else if (type == "DIGITAL")
                                {
                                    return new DigitalBook(id, title, author,
                                        reader.GetDouble("file_size_mb"),
                                        reader.GetString("format"));
                                }
                                else if (type == "AUDIO")
                                {
                                    return new AudioBook(id, title, author,
                                        reader.GetInt32("duration_minutes"),
                                        reader.GetString("narrator"));
                                }
                            }
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                Console.WriteLine("Database error occurred. Operation failed.");
            }
            // If book not found or error occured
            return null;
        }

        // Fetches all books from the database and returns them as an array.
        public Book[] GetAll()
        {
            List<Book> bookList = new List<Book>();
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "SELECT * FROM books";
                    using (var command = new MySqlCommand(sql, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            int id = reader.GetInt32("id");
                            string type = reader.GetString("type");
                            string title = reader.GetString("title");
                            string author = reader.GetString("author");

                            // Create the specific object based on the stored book type
                            if (type == "PHYSICAL")
                            {
                                bookList.Add(new PhysicalBook(id, title, author, reader.GetInt32("pages"), reader.GetInt32("available_copies")));
                            }
                            else if (type == "DIGITAL")
                            {
                                bookList.Add(new DigitalBook(id, title, author, reader.GetDouble("file_size_mb"), reader.GetString("format")));
                            }
                            else if (type == "AUDIO")
                            {
                                bookList.Add(new AudioBook(id, title, author, reader.GetInt32("duration_minutes"), reader.GetString("narrator")));
                            }
                        }
                    }
                }
            }
            catch (MySqlException)
            {
                Console.WriteLine("Database error occurred. Operation failed.");
            }
            return bookList.ToArray();
        }

        // Updates an existing book record. Primarily used for adjusting stock (AvailableCopies).
        public bool Update(Book book)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    // Update available copies by book ID
                    string sql = "UPDATE books SET available_copies = @copies WHERE id = @id";
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", book.Id);

                        // Only physical books have copies to update
                        if (book is PhysicalBook pb)
                        {
                            command.Parameters.AddWithValue("@copies", pb.AvailableCopies);
                        }
                        else
                        {
                            command.Parameters.AddWithValue("@copies", DBNull.Value);
                        }

                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException)
            {
                Console.WriteLine("Database error occurred. Operation failed.");
                return false;
            }
        }

        // Removes a book record from the database by its ID.
        public bool Delete(int id)
        {
            try
            {
                using (var connection = new MySqlConnection(_connectionString))
                {
                    connection.Open();
                    string sql = "DELETE FROM books WHERE id = @id";
                    using (var command = new MySqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        int rowsAffected = command.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
            }
            catch (MySqlException)
            {
                Console.WriteLine("Database error occurred. Operation failed."); 
                return false;
            }
        }
    }
}

