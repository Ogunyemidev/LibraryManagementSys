using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using LibraryManager;

namespace Libraryinformation;

public class Library
{
    public static List<Book> allBooks = new List<Book>();

    public static HashSet<string> allBookTitles = new HashSet<string>();

    private static Dictionary<string, Book> BookDB = new Dictionary<string, Book>();

    static Queue<Member> memberQueue = new Queue<Member>();

    static Stack<string> bookStack = new Stack<string>();

    public static void AddBook(Book book)
    {
        allBooks.Add(book);
        allBookTitles.Add(book.Title);
        BookDB[book.Isbn] = book;
        bookStack.Push($"Added book: {book.Title}");

        Console.WriteLine($"Book '{book.Title}' added to the library.");

        public static void RemoveBook(string isbn)
        {
            if (BookDB.TryGetValue(isbn, out Book book))
            {
                allBooks.Remove(book);
                allBookTitles.Remove(book.Title);
                BookDB.Remove(isbn);
                bookStack.Push($"Removed book: {book.Title}");

                Console.WriteLine($"Book '{book.Title}' removed from the library.");
            }
            else
            {
                Console.WriteLine($"Book with ISBN {isbn} not found.");
            }
        }

        public static Book FindBookByISBN(string isbn)
        {
            if (BookDB.TryGetValue(isbn, out Book book))
            {
                return book;
            }
            else
            {
                Console.WriteLine($"Book with ISBN {isbn} not found.");
                return null;
            }
        }
        public static void BorrowBook(Member member)
        {
            memberQueue.Enqueue(member);
            Console.WriteLine($"Member '{member.Name}' added to the queue.");
        }
        public static void nextBorrower()
        {
            if (memberQueue.Count > 0)
            {
                Member nextMember = memberQueue.Dequeue();
                Console.WriteLine($"Next borrower: {nextMember.Name}");
            }
            else
            {
                Console.WriteLine("No borrowers in the queue.");
            }
        }
        public static void UndoLastAction()
        {
            if (bookStack.Count > 0)
            {
                string lastAction = bookStack.Pop();
                Console.WriteLine($"Undoing last action: {lastAction}");
            }
            else
            {
                Console.WriteLine("No actions to undo.");
            }
            
        }
    }
}