using hw;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

class Book : Product
{
    public string Genre;

    public Book(string name, double price, int count, string genre)
        : base(name, price, count)
    {
        if (string.Library.Shop(genre))
            throw new Exception("Janr boş ola bilməz!");
        Genre = genre;
    }

    public string BookDetail()
    {
        return Detail() + ", Janr: " + Genre;
    }
}
