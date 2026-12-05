using System.Drawing;
using System.Reflection;
using System.Security.Cryptography.X509Certificates;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace C50_GSat_Basics04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region question 1
            //Create a one - dimensional array double[] prices with the values 25.5, 40.0, 33.75.Print
            //the second price(index 1)

            double[] prices = new double[] { 25.5, 40.0, 33.75 };
            Console.WriteLine(prices[1]);
            #endregion

            #region question 2
            //Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
            //shelf 1 has 1, 4 copies.Print the number of copies on shelf 1, slot 0.
            int[,] shelfCopies = new int[2, 2]{ { 3, 5 },
                                              { 1, 4 } };
            Console.WriteLine(shelfCopies[1, 0]);
            #endregion

            #region question 3
            //Write a method called PrintWelcomeMessage that takes no parameters and prints
            //"Welcome to the Library!".Call it from Main.
            static void printWelcomeMessage()
            {
                Console.WriteLine("Welcome to the Library!");
            }
            printWelcomeMessage();

            #endregion

            #region question 4

            //Write a method PrintBookTitle(string title) that prints "Book title: " + title.Call it with
            //"Clean Code".
            static void printBookTitle(string title)
            {
                Console.WriteLine("Book title: " + title);
            }
            printBookTitle("Clean Code");
            #endregion

            #region question 5
            //Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
            //int pages = 400; and print pages afterward. What do you expect to see, and why?

            static void AddBonusPages(int pages)
            {
                pages += 50;
            }

            int pages = 400;
            AddBonusPages(pages);
            Console.WriteLine(pages);

            //Output=400
            //why? because we passed the value of pages not a reference
            #endregion

            #region question 6
            //Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0].Call it
            //with double[] prices = { 25.5, 40.0 }; and print prices[0] afterward.What do you expect to
            //see, and why?
            static void ApplyDiscount(double[] prices)
            {
                prices[0] -= 5;
            }
            double[] prices2 = { 25.5, 40.0 };
            ApplyDiscount(prices2); 
            Console.WriteLine(prices2[0]);

            //Output= 20.5
            //why? because array is a reference type
            #endregion

            #region question 7
            //Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
            //Call it and print pages afterward. How is the result different from question 5 ?
            static void AddBonusPagesByRef(ref int pages)
            {
                pages += 50;
            }
            int pages2 = 400;
            AddBonusPagesByRef(ref pages2);
            Console.WriteLine(pages2);
            //Output=450
            //why? because reference type change the original value
            #endregion

            #region question 8
            //Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
            //new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
            //afterward.
            static void ReplaceArray(ref double[] prices)
            {
                prices = new double[] { 10.0, 12.5, 15.0 };
            }
            ReplaceArray(ref prices2);
            Console.WriteLine(prices2.Length);
            #endregion

            #region question 9
            //Write a method bool TryGetPrice(string title, out double price) that returns true and sets
            //price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0.Call it
            //and print the price if found
            static bool TryGetPrice(string title,out double price){
                if(title == "Clean Code")
                {
                    price = 25.5;
                    return true;
                }
                else
                {
                    price = 0;
                    return false;
                }

            }
            double price;

            if (TryGetPrice("Clean Code", out price))
            {
                Console.WriteLine(price);
            }

            #endregion

            #region question 10
            //Write a method PrintBookInfo(string title, int pages = 300) where pages is optional.Call
            //it once with only a title, and once passing both a title and pages.
            static void PrintBookInfo(string title,int pages = 300)
            {
                Console.WriteLine($"Book title: {title}, Pages: {pages}");
            }
            PrintBookInfo("java");
            PrintBookInfo("python", 500);
            #endregion

            #region question 11
            //Using the PrintBookInfo method from the question above, call it by naming the
            //parameters, passing pages before title
            PrintBookInfo(pages:400, title: "c#");
            #endregion

            #region question 12
            //Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
            //Call it with three book titles.
            static void PrintAllTitles(params string[] titles)
            {
                foreach (string title in titles)
                {
                    Console.WriteLine($"Book title: {title}");
                }
            }
            PrintAllTitles("C# Programming", "Java Programming", "Python Programming");
            #endregion


        }
    }
}