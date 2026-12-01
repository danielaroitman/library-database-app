using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    internal class DigitalBook : Book
    {
        public double FileSizeMB { get; set; }
        public string Format { get; set; }

        // Constractor calls base class constructor
        public DigitalBook(int id, string title, string author, double fileSizeMB, string format) : base(id, title, author)
        {
            this.FileSizeMB = fileSizeMB;
            this.Format = format;
        }

        // Override to provide DigitalBook specific output format
        public override void PrintInfo()
        {
            Console.WriteLine($"Digital Book; {Id}; {Title}; {Author}; {FileSizeMB}; {Format}");
        }
    }
}
