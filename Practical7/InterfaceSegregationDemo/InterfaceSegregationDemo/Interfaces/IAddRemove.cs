using InterfaceSegregationDemo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceSegregationDemo.Interfaces
{
    public interface IAddRemove
    {
        void AddBook(Book book);
        void RemoveBook(string bookId);
    }
}
