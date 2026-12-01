using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    internal class Library
    {
        private readonly IBookRepository _repository;
        public Library()
        {
            // Initialize with the MySQL implementation of the repository
            _repository = new MySqlBookRepository();
        }

        // Adds a book to the system after validation.
        public bool AddBook(Book book)
        {
            // Input validation
            if (book == null)
                return false;

            return _repository.Add(book);

        }

        // Finds a specific book by its unique identifier.
        public Book FindById(int id)
        {
            return _repository.GetById(id);
        }

        // Checks existence, executes the borrow action and updates the database if necessary.
        public bool BorrowBook(int id)
        {
            Book book = FindById(id);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return false;
            }
            bool success = book.Borrow();

            if (success && book is PhysicalBook)
            {
                _repository.Update(book);
            }

            return success;
        }

        // Handles the return logic and persists changes for physical books.
        public bool ReturnBook(int id)
        {
            Book book = FindById(id);
            if (book == null)
            {
                Console.WriteLine("Book not found.");
                return false;
            }

            bool success = book.Return();

            if (success && book is PhysicalBook)
            {
                _repository.Update(book);
            }
            return success;
        }
        // Displays information for all books currently in the database.
        public void PrintAllBooks()
        {
            Book[] allBooks = _repository.GetAll();
            foreach (var book in allBooks)
            {
                // Polymorphic call to PrintInfo
                book.PrintInfo();
            }
        }

        // Generates a report for audio books, showing total duration and the longest book.
        public void AudioBookReport()
        {
            int totalListeningTime = 0;
            AudioBook longestAudioBook = null;
            Book[] allBooks = _repository.GetAll();

            foreach (var book in allBooks)
            {
                // Safe checking and downcasting
                if (book is AudioBook ab) 
                {
                    // Calculate total listening time and find the longest audio book
                    totalListeningTime += ab.DurationMinutes;
                    if (longestAudioBook == null || ab.DurationMinutes > longestAudioBook.DurationMinutes)
                    {
                        longestAudioBook = ab;
                    }
                }
            }

            if (longestAudioBook != null)
            {
                Console.WriteLine($"{totalListeningTime}; {longestAudioBook.DurationMinutes}");
            }
        }

        // Prints a report of all physical books that are currently out of stock.
        public void PhysicalBookReport()
        {
            Book[] allBooks = _repository.GetAll();
            bool first = true;

            foreach (Book book in allBooks)
            {
                // Using 'as' for safe downcasting
                PhysicalBook pb = book as PhysicalBook;

                // Checks if the book is physical and out of stock
                if (pb != null && pb.AvailableCopies == 0)
                {
                    if (!first)
                    {
                        Console.Write("; ");
                    }

                    Console.Write($"{pb.Id}; {pb.Title}");
                    first = false;
                }
            }
            Console.WriteLine();
        }

        // Generates a report for digital books, showing total storage size and the largest file.
        public void DigitalBookReport()
        {
            double totalFileSize = 0;
            DigitalBook largestDigitalBook = null;
            Book[] allBooks = _repository.GetAll();

            foreach (Book book in allBooks)
            {
                // Safe downcasting for DigitalBook 
                DigitalBook db = book as DigitalBook;
                // Sum up file sizes and track the largest digital book
                if (db != null)
                {
                    totalFileSize += db.FileSizeMB;
                    if (largestDigitalBook == null || db.FileSizeMB > largestDigitalBook.FileSizeMB)
                    {
                        largestDigitalBook = db;
                    }
                }
            }
            // Print the result
            if (largestDigitalBook != null)
            {
                Console.WriteLine($"{totalFileSize}; {largestDigitalBook.FileSizeMB}");
            }
        }
    }
}
