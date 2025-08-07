using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace functions_advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            book shop = new book();

            Console.WriteLine("Welcome to book shop.");
            Console.Write("Do you want to see the lists of books and buy? (y = yes/n = return book): ");
            string choice = Console.ReadLine().ToLower();

            if(choice == "y")
            {
                shop.showBooks();

                Console.Write("Enter choice of book you want to borrow (1, 2, 3): ");
                string bookChoice = Console.ReadLine();

                int days = 0;

                if(bookChoice == "1")
                {
                    shop.bookName = "Alphabets";
                    shop.bookId = "34RDB45";
                    shop.bookAuthor = "ABC";
                    shop.bookPrice = 100;

                    Console.WriteLine($"Book name: {shop.bookName}.");
                    Console.WriteLine($"Book name: {shop.bookId}.");
                    Console.WriteLine($"Book name: {shop.bookAuthor}.");
                    Console.WriteLine($"Book name: {shop.bookPrice}.");

                    Console.Write("Enter number of days you want to borrow for: ");
                    days = int.Parse(Console.ReadLine());

                    shop.borrow(shop.bookName, days);
                }

                else if(bookChoice == "2")
                {
                    shop.bookName = "Numbers";
                    shop.bookId = "7E3WYB5Z";
                    shop.bookAuthor = "DEF AAA";
                    shop.bookPrice = 150;

                    Console.WriteLine($"Book name: {shop.bookName}.");
                    Console.WriteLine($"Book name: {shop.bookId}.");
                    Console.WriteLine($"Book name: {shop.bookAuthor}.");
                    Console.WriteLine($"Book name: {shop.bookPrice}.");

                    Console.Write("Enter number of days you want to borrow for: ");
                    days = int.Parse(Console.ReadLine());

                    shop.borrow(shop.bookName, days);
                }

                else if(bookChoice == "3")
                {
                    shop.bookName = "Vowels";
                    shop.bookId = "1RTY67UN";
                    shop.bookAuthor = "ZZZ";
                    shop.bookPrice = 300;

                    Console.WriteLine($"Book name: {shop.bookName}.");
                    Console.WriteLine($"Book name: {shop.bookId}.");
                    Console.WriteLine($"Book name: {shop.bookAuthor}.");
                    Console.WriteLine($"Book name: {shop.bookPrice}.");

                    Console.Write("Enter number of days you want to borrow for: ");
                    days = int.Parse(Console.ReadLine());

                    shop.borrow(shop.bookName, days);
                }

                else
                {
                    Console.WriteLine("Invalid choice!");
                }
            }

            else if(choice == "n")
            {
                shop.retrn();
            }

            else
            {
                Console.WriteLine("Invalid choice!");
            }
        }
    }
}


class book {
    public string bookName;
    public string bookId;
    public string bookAuthor;
    public int bookPrice;

    public void showBooks()
    {
        Console.WriteLine("1: Alphabets.");
        Console.WriteLine("2: Numbers.");
        Console.WriteLine("3: Vowels.");
    }

    public void borrow(string bookName, int days)
    {
        if( bookName == "Alphabets" || bookName == "Numbers" || bookName == "Vowels" )
        {
            Console.WriteLine($"You borrowed {bookName} for {days} days.");
        }
        else
        {
            Console.WriteLine($"{bookName} does not exist!");
        }
    }

    public void retrn()
    {
        Console.Write("Enter book name you want to return: ");
        string book = Console.ReadLine().ToLower();

        if(book == "alphabets" || book == "numbers" || book == "vowels")
        {
            Console.WriteLine($"You returned {book} successfully!");
        }
        else
        {
            Console.WriteLine("Invalid book!");
        }
    }
}