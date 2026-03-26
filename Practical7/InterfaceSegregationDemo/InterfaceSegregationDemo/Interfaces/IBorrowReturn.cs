namespace InterfaceSegregationDemo.Interfaces;

public interface IBorrowReturn
{ 
    void BorrowBook(string bookId);
    void ReturnBook(string bookId);
}
