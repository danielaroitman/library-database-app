using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    internal class PhysicalBook : Book
    {
        public int Pages { get; set; }
        public int AvailableCopies { get; set; }

        // Constractor calls base class constructor
        public PhysicalBook(int id, string title, string author, int pages, int availableCopies) : base(id, title, author)
        {
            this.Pages = pages;
            this.AvailableCopies = availableCopies;
        }
        
        // Override borrow behavior, only possible if copies are available
        public override bool Borrow()
        {
            if (AvailableCopies > 0)
            {
                AvailableCopies--;
                return true;
            }
            return false;
        }

        // Override borrow behavior, increases available copies
        public override bool Return()
        {
            AvailableCopies++;
            return true;
        }

        // Override to provide PhysicalBook specific output format
        public override void PrintInfo()
        {
            Console.WriteLine($"Physical Book; {Id}; {Title}; {Author}; {Pages}; {AvailableCopies}");
        }
    }
}
