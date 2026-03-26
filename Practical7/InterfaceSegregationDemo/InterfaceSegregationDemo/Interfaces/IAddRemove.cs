using InterfaceSegregationDemo.Models;

namespace InterfaceSegregationDemo.Interfaces;

public interface IAddRemove
{
    void AddBook(Book book);
    void RemoveBook(string bookId);
}
