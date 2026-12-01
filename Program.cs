using Assignment1;
using MySql.Data.MySqlClient;

Library library = new Library();
bool running = true;

while (running)
{
    try
    {
        // Read user choice and clean whitespace
        string choiceInput = Console.ReadLine().Trim();
        if (string.IsNullOrEmpty(choiceInput)) continue;

        int choice = int.Parse(choiceInput);

        switch (choice)
        {
            // Add physical book
            case 1: 
                {
                    int id = int.Parse(Console.ReadLine().Trim());
                    string title = Console.ReadLine();
                    string author = Console.ReadLine();
                    int pages = int.Parse(Console.ReadLine().Trim());
                    int copies = int.Parse(Console.ReadLine().Trim());

                    bool added = library.AddBook(new PhysicalBook(id, title, author, pages, copies));
                    Console.WriteLine(added ? "Book added successfuly" : "Error, book not added");
                    break;
                }

            // Add digital book
            case 2: 
                {
                    int id = int.Parse(Console.ReadLine().Trim());
                    string title = Console.ReadLine();
                    string author = Console.ReadLine();
                    double fileSize = double.Parse(Console.ReadLine().Trim());
                    string format = Console.ReadLine();

                    bool added = library.AddBook(new DigitalBook(id, title, author, fileSize, format));
                    Console.WriteLine(added ? "Book added successfuly" : "Error, book not added");
                    break;
                }

            // Add audio book
            case 3: 
                {
                    int id = int.Parse(Console.ReadLine().Trim());
                    string title = Console.ReadLine();
                    string author = Console.ReadLine();
                    int duration = int.Parse(Console.ReadLine().Trim());
                    string narrator = Console.ReadLine();

                    bool added = library.AddBook(new AudioBook(id, title, author, duration, narrator));
                    Console.WriteLine(added ? "Book added successfuly" : "Error, book not added");
                    break;
                }

            // Print all books using polymorphism
            case 4: 
                library.PrintAllBooks();
                break;

            // Borrow book
            case 5: 
                {
                    int id = int.Parse(Console.ReadLine().Trim());
                    bool isBorrow = library.BorrowBook(id);
                    Console.WriteLine(isBorrow ? "Book borrowed successfuly" : "Error, book not borrowed");
                    break;
                }

            // Return book
            case 6: 
                {
                    int id = int.Parse(Console.ReadLine().Trim());
                    bool isReturn = library.ReturnBook(id);
                    Console.WriteLine(isReturn ? "Book returned successfuly" : "Error, book not returned");
                    break;
                }

            // Digital Book Report
            case 7: 
                library.DigitalBookReport();
                break;

            // Audio Book Report
            case 8: 
                library.AudioBookReport();
                break;

            // Physical Book Report
            case 9: 
                library.PhysicalBookReport();
                break;

            // Exit
            case 10: 
                running = false;
                break;

            default:
                // Handle invalid menu numbers
                Console.WriteLine("Invalid input. Please try again.");
                break;
        }
    }
    catch (MySqlException)
    {
        // Caught if a database connection or query error occurs
        Console.WriteLine("Database error occurred. Operation failed.");
    }
    catch (FormatException)
    {
        // Caught if user enters text where a number was expected
        Console.WriteLine("Invalid input. Please try again.");
    }
    catch (Exception)
    {
        // Cought any other unexpected errors
        Console.WriteLine("Invalid input. Please try again.");
    }
}