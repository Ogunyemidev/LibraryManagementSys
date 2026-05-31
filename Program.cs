using System;
using LibraryManager;
using Libraryinformation;

namespace LibraryManagementSys
{
    class Program
    {
        static void Main(string[] args)
        {
            Book book1 = new Book("978-3-16-148410-0", "The Great Gatsby", "F. Scott Fitzgerald", "Fiction", true);
            Book book2 = new Book("978-0-14-044913-6", "Crime and Punishment", "Fyodor Dostoevsky", "Classic", true);
            Book book3 = new Book("978-0-452-28423-4", "To Kill a Mockingbird", "Harper Lee", "Fiction", true);

            Library.AddBook(book1);
            Library.AddBook(book2);
            Library.AddBook(book3);
        }
        
    }
}