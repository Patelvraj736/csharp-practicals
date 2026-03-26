using InterfaceSegregationDemo.Interfaces;

namespace InterfaceSegregationDemo.UserType;

public class Member : IBorrowReturn, ISearch
{
    /// <summary>
    /// borrow book
    /// </summary>
    public void BorrowBook(string bookId)
    {
        Console.WriteLine($"Borrowed book {bookId}");
    }

    /// <summary>
    /// returns book
    /// </summary>
    public void ReturnBook(string bookId)
    {
        Console.WriteLine($"Returned book {bookId}");
    }

    /// <summary>
    /// searching book
    /// </summary>
    public void Search(string bookId)
    {
        Console.WriteLine($"Searching book with Id {bookId}");
    }
}
