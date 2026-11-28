using System.Drawing;
using System.Reflection;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Session04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            //-Q01. Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print the second price(index 1).
            //double[] prices = { 25.5, 40.0, 33.75 };
            //Console.WriteLine(prices[1]);
            #endregion
            #region Question 2
            //-Q02. Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            //int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
            //Console.WriteLine(shelfCopies[1, 0]);
            #endregion
            #region Question 3
            //-Q03. Write a method called PrintWelcomeMessage that takes no parameters and prints "Welcome to the Library!".Call it from Main.
            //void PrintWelcomeMessage()
            //{
            //    Console.WriteLine("Welcome to the Library!");
            //}
            //PrintWelcomeMessage();
            #endregion
            #region Question 4
            //-Q04. Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with "Clean Code"            //void PrintBookTitle(string title)
            //{
            //    Console.WriteLine("Book title: " + title);
            //}
            //PrintBookTitle("Clean Code");
            #endregion
            #region Question 5
            //-Q05. Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable int pages = 400; and print pages afterward. What do you expect to see, and why?

            //void AddBonusPages(int pages)
            //{
            //    pages += 50;
            //}
            //int pages = 400;
            //AddBonusPages(pages);
            //Console.WriteLine(pages);

            ////I expect to see 400 because C# passes the integer value by value. The method receives a copy of the original variable, so adding 50 changes only the local copy, not the original `pages` variable.
            #endregion
            #region Question 6
            //-Q06. Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to see, and why?
            //void ApplyDiscount(double[] prices)
            //{
            //    prices[0] -= 5;
            //}
            //double[] prices = { 25.5, 40.0 };
            //ApplyDiscount(prices);
            //Console.WriteLine(prices[0]);

            ////I expect to see 20.5 because arrays are reference types in C#. The method receives a copy of the reference, but both references point to the same array in memory. Therefore, modifying prices[0] inside the method affects the original array.
            #endregion
            #region Question 7
            //-Q07. Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref. Call it and print pages afterward. How is the result different from question 5?
            //void AddBonusPagesByRef(ref int pages)
            //{
            //    pages += 50;
            //}
            //int pages = 400;
            //AddBonusPagesByRef(ref pages);
            //Console.WriteLine(pages);

            ////I expect to see 450 because the ref keyword allows the method to modify the original variable directly.
            #endregion
            #region Question 8
            //-Q08. Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length afterward.
            //void ReplaceArray(ref double[] prices)
            //{
            //    prices = new double[] { 10.0, 12.5, 15.0 };
            //}
            //double[] prices = { 25.5, 40.0, 33.75 };
            //ReplaceArray(ref prices);
            //Console.WriteLine(prices.Length);

            //I expect to see 3 because the method uses the `ref` keyword, allowing it to replace the original array reference with a new array containing three elements.Therefore, the original `prices` variable now refers to the new array.
            #endregion
            #region Question 9
            //-Q09. Write a method bool TryGetPrice(string title, out double price) that returns true and sets price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it and print the price if found.
            //bool TryGetPrice(string title, out double price)
            //{
            //    if (title == "Clean Code")
            //    {
            //        price = 25.5;
            //        return true;
            //    }
            //    else
            //    {
            //        price = 0;
            //        return false;
            //    }
            //}
            //TryGetPrice("Clean Code", out double price);
            //Console.WriteLine(price);

            #endregion
            #region Question 10
            //-Q10. Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call it once with only a title, and once passing both a title and pages.
            //void PrintBookInfo(string title, int pages = 300)
            //{
            //    Console.WriteLine($"Book title: {title}, Pages: {pages}");
            //}
            //PrintBookInfo("Clean Code");
            //PrintBookInfo("The Pragmatic Programmer", 352);
            #endregion
            #region Question 11
            //-Q11. Using the PrintBookInfo method from the question above, call it by naming the parameters, passing pages before title.
            //PrintBookInfo(pages: 400, title: "Refactoring");
            #endregion
            #region Question 12
            //-Q12. Write a method PrintAllTitles(params string[] titles) that prints each title on its own line. Call it with three book titles
            void PrintAllTitles(params string[] titles)
            {
                foreach (var title in titles)
                {
                    Console.WriteLine(title);
                }
            }
            PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            #endregion
        }
    }
}
