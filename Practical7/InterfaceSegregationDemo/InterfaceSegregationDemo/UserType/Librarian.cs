using InterfaceSegregationDemo.Interfaces;
using InterfaceSegregationDemo.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace InterfaceSegregationDemo.UserType
{
    public class Librarian : IBorrowReturn, ISearch, IAddRemove
    {
        /// <summary>
        /// Borrows Book
        /// </summary>
        public void BorrowBook(string bookId)
        {
            Console.WriteLine($"Borrowed book {bookId}");
        }

        /// <summary>
        /// Returns Book
        /// </summary>
        public void ReturnBook(string bookId)
        {
            Console.WriteLine($"Returned book {bookId}");
        }
        /// <summary>
        /// Searching Book
        /// </summary>
        public void Search(string bookId)
        {
            Console.WriteLine($"Searching book with Id {bookId}");
        }
        /// <summary>
        /// Add Book
        /// </summary>
        public void AddBook(Book bookId)
        {
            Console.WriteLine($"Adding new book with Id : {bookId}");
        }
        /// <summary>
        /// Remove Book
        /// </summary>
        public void RemoveBook(string bookId)
        {
            Console.WriteLine($"Removing new book with Id : {bookId}");
        }
    }
}
