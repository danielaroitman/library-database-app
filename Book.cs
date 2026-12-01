using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    public abstract class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(int id, string title, string author)
        {
            this.Id = id;
            this.Title = title;
            this.Author = author;
        }

        // Virtual method, default borrowing behavior (can be overridden)
        public virtual bool Borrow()
        {
            return true;
        }

        //virtual method, default returning behavior (can be override)
        public virtual bool Return()
        {
            return true;
        }

        // Virtual method used for runtime polymorphism
        public virtual void PrintInfo()
        {
            Console.WriteLine($"Book: {Id}; {Title}; {Author}");
        }
    }
}
