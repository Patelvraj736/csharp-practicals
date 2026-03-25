using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceSegregationDemo.Interfaces
{
    public interface IBorrowReturn
    { 
        void BorrowBook(string bookId);
        void ReturnBook(string bookId);
    }
}
