using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    internal class AudioBook: Book
    {
        public int DurationMinutes { get; set; }
        public string Narrator { get; set; }

        // Constractor calls base class constructor
        public AudioBook(int id, string title, string author, int durationMinutes, string narrator) : base(id, title, author)
        {
            this.DurationMinutes = durationMinutes;
            this.Narrator = narrator;
        }

        // Override to provide AudioBook specific output format
        public override void PrintInfo()
        {
            Console.WriteLine($"Audio Book; {Id}; {Title}; {Author}; {DurationMinutes}; {Narrator}");
        }
    }
}
