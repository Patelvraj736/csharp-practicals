using InterfaceSegregationDemo.Models;
using InterfaceSegregationDemo.UserType;

namespace InterfaceSegregation
{
    namespace ISP
    {
        class Program
        {
            static void Main()
            {
                Console.WriteLine("Librarian");
                Librarian librarian = new Librarian();
                Book book = new Book
                {
                    BookId = "101",
                    BookAuthor = "Vraj",
                    BookName = "Life Goals"
                };
                librarian.AddBook(book);
                librarian.BorrowBook(book.BookId);
                librarian.ReturnBook(book.BookId);
                librarian.Search(book.BookId);
            }
        }
    }
}