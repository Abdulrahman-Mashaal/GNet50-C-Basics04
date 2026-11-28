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
            
            void AddBonusPages(int pages)
            {
                pages += 50;
            }
            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);

            //I expect to see 400 because C# passes the integer value by value. The method receives a copy of the original variable, so adding 50 changes only the local copy, not the original `pages` variable.
            #endregion
        }
    }
}
