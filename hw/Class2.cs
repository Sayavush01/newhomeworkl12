using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
class Program
{
    static void Main()
    {
        Console.Write("Neçə kitab əlavə etmək istəyirsiniz?: ");
        int n = int.Parse(Console.ReadLine());
        Book[] books = new Book[n];

        for (int i = 0; i < n; i++)
        {
            Console.WriteLine(i + 1 + ". kitab:");
            Console.Write("Ad: ");
            string name = Console.ReadLine();

            Console.Write("Qiymət: ");
            double price = double.Parse(Console.ReadLine());

            Console.Write("Say: ");
            int count = int.Parse(Console.ReadLine());

            Console.Write("Janr: ");
            string genre = Console.ReadLine();

            books[i] = new Book(name, price, count, genre);
        }

        while (true)
        {
            Console.WriteLine("1. Qiymətə görə filterlə");
            Console.WriteLine("2. Bütün kitabları göstər");
            Console.WriteLine("0. Çıxış");
            Console.Write("Seçim: ");
            string choice = Console.ReadLine();

            if (choice == "0")
                break;
            else if (choice == "1")
            {
                Console.Write("Minimum qiymət: ");
                double min = double.Parse(Console.ReadLine());
                Console.Write("Maksimum qiymət: ");
                double max = double.Parse(Console.ReadLine());

                for (int i = 0; i < books.Length; i++)
                    if (books[i].Price >= min && books[i].Price <= max)
                        Console.WriteLine(books[i].BookDetail());
            }
            else if (choice == "2")
            {
                for (int i = 0; i < books.Length; i++)
                    Console.WriteLine(books[i].BookDetail());
            }
            else
            {
                Console.WriteLine("Yanlış seçim!");
            }
        }
    }
}
