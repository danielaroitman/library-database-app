using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment1
{
    public interface IBookRepository
    {
        bool Add(Book book);
        Book? GetById(int id);
        Book[] GetAll();
        bool Update(Book book);
        bool Delete(int id);
    }
}
