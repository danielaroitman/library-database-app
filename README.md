# Library Database & Reporting App

A console application that stores a multi-type book catalog in MySQL and produces reports from it, built as a university course assignment.

**Tools:** C#, .NET 8, MySQL, SQL

## What it shows
- **Database design:** one `books` table (`schema.sql`) holds physical, digital, and audio books, using an `ENUM` type column and nullable type-specific fields.
- **Full CRUD in SQL:** create, read, update, and delete operations behind a repository interface (`IBookRepository` → `MySqlBookRepository`).
- **Parameterized queries:** every query uses parameters (`@id`, `@title`, …) to prevent SQL injection.
- **Reports from database records:** total and longest audio duration, total and largest digital file size, and out-of-stock physical books.
- **Object-oriented mapping:** each database row becomes the matching `PhysicalBook`, `DigitalBook`, or `AudioBook` object.

## How to run
1. Create the database: run `schema.sql` in MySQL.
2. Set your connection string as an environment variable (PowerShell):
   ```
   $env:LIBRARY_DB_CONNECTION="server=localhost;port=3306;database=library_db;user=root;password=YOUR_PASSWORD"
   ```
3. Run: `dotnet run`

## Menu
1–3 add a physical / digital / audio book · 4 list all books · 5 borrow · 6 return · 7 digital report · 8 audio report · 9 physical (out-of-stock) report · 10 exit
