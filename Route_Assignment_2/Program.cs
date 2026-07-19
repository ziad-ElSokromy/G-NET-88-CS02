using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Route_Assignment_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //int pages = 464;
            //if(pages > 300)
            //{
            //    Console.WriteLine("Long book.");
            //}
            //else
            //{
            //    Console.WriteLine("Short book.");
            //}

            #endregion

            #region Question 2
            //int pages = 464;
            //bool isAvailable = true;

            //if (pages > 300 && isAvailable)
            //{
            //    Console.WriteLine("You can borrow the book.");
            //}
            #endregion

            #region Question 3
            //string title = "Refactoring";

            //switch(title)
            //{
            //    case "Clean Code":
            //        Console.WriteLine("Great choice.");
            //        break;
            //    case "Refactoring":
            //        Console.WriteLine("Nice Pick.");
            //        break;
            //    default:
            //        Console.WriteLine("Never heard of it!!!");
            //        break;
            //}

            // An other way by shorthand switch
            //string message = title switch
            //{
            //    "Clean Code" => "Great choice!",
            //    "Refactoring" => "Nice pick!",
            //    _ => "Never heard of it"
            //};

            //Console.WriteLine(message);

            #endregion

            #region Question 4

            //string[] books = { "Clean Code", "The PragmaticProgrammer", "Refactoring" };

            //for (int i = 0; i < books.Length; i++)
            // {
            //     Console.WriteLine($"{i + 1}: {books[i]}");
            // }

            // // Using foreach loop
            // foreach (string book in books)
            // {
            //     Console.WriteLine(book);
            // }


            #endregion

            #region Question 5

            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //while(books.Length > 0)
            //{
            //    Console.WriteLine(books[0]);
            //    Console.WriteLine(books[1]);
            //    Console.WriteLine(books[2]);
            //    break; // to avoid infinite loop since we are not modifying the array
            //}

            #endregion

            #region Question 6
            //int i  = 0;

            //do
            //{
            //    Console.WriteLine("Checking book...");
            //    i++;
            //}
            //while (i < 3);

            #endregion

            #region Question 7
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //foreach(string book in books)
            //{
            //    Console.WriteLine(book);
            //}

            #endregion

            #region Question 8
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //for (int i = 0; i < books.Length; i++)
            //{
            //    Console.WriteLine(books[i]);
            //    if (books[i] == "Refactoring")
            //    break; // Exit the loop if the book is "Refactoring"
            //}

            #endregion

            #region Question 9
            //string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

            //for (int i = 0; i < books.Length; i++)
            //{
            //    if (books[i] == "The Pragmatic Programmer")
            //        continue; // Skip the rest of the loop for "The Pragmatic Programmer"

            //    Console.WriteLine(books[i]);
            //}

            #endregion

        }
    }
}
