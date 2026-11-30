//Console.WriteLine("El GazaR");

#region Question 1
//Q1. Create a one-dimensional array double[] prices with the values 25.5, 40.0, 33.75. Print
//the second price (index 1).

//double[] prices = { 25.5, 40.0, 33.75 };
//Console.WriteLine(prices[1]);

#endregion

#region Question 2
//Q2. Create a 2x2 multidimensional array int[,] shelfCopies where shelf 0 has 3, 5 copies and
//shelf 1 has 1, 4 copies. Print the number of copies on shelf 1, slot 0.

//int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };
//Console.WriteLine(shelfCopies[1, 0]);

#endregion

#region Question 3
//Q3. Write a method called PrintWelcomeMessage that takes no parameters and prints
//"Welcome to the Library!".Call it from Main.

//static void PrintWelcomeMessage()
//{
//    Console.WriteLine("Welcome to the Library!");
//}
//PrintWelcomeMessage();

#endregion

#region Question 4
//Q4. Write a method PrintBookTitle(string title) that prints "Book title: " + title. Call it with
//"Clean Code".
//static void PrintBookTitle(string title)
//{
//    Console.WriteLine("Book title: " + title);
//}
//PrintBookTitle("Clean Code");
#endregion

#region Question 5
//Q5. Write a method AddBonusPages(int pages) that adds 50 to pages. Call it with a variable
//int pages = 400; and print pages afterward. What do you expect to see, and why?

// ==> This change will not affect the original variable in Main because pages is passed by value.
//static void AddBonusPages(int pages)
//{
//    pages += 50;
//    Console.WriteLine(pages);

//}
//int pages = 400;
//AddBonusPages(pages);
//Console.WriteLine(pages);

#endregion

#region Question 6
//Q6. Write a method ApplyDiscount(double[] prices) that subtracts 5 from prices[0]. Call it
//with double[] prices = { 25.5, 40.0 }
//; and print prices[0] afterward. What do you expect to
//see, and why?

//static void ApplyDiscount(double[] prices)
//{
//    Console.WriteLine(prices[0]);
//    prices[0] -= 5;
//    Console.WriteLine(prices[0]);
//}
//double[] prices = { 25.5, 40.0 };
//ApplyDiscount(prices);
//// this change will affect the original variable in Main because arrays are reference types, so the method modifies the same array in memory.
//Console.WriteLine(prices[0]);
#endregion

#region Question 7
//Q7. Rewrite the method from question 5 as AddBonusPagesByRef(ref int pages) using ref.
//Call it and print pages afterward. How is the result different from question 5?

// ==> This change will affect the original variable in Main because pages is passed by reference using the ref keyword, so the method modifies the same variable in memory.
//static void AddBonusPagesByRef(ref int pages)
//{
//    Console.WriteLine(pages);
//    pages += 50;
//    Console.WriteLine(pages);
//}
//int pages = 400;
//AddBonusPagesByRef(ref pages);
//AddBonusPagesByRef(ref pages);
//Console.WriteLine(pages);

#endregion

#region Question 8

//Q8.Write a method ReplaceArray(ref double[] prices) that replaces prices entirely with a
//new array { 10.0, 12.5, 15.0 }.Call it with your prices array and print prices.Length
//afterward.

//static void ReplaceArray(ref double[] prices)
//{
//    prices = new double[] { 10.0, 12.5, 15.0 };
//}

//double[] prices = { 25.5, 40.0, 33.75 };
//ReplaceArray(ref prices);

//for (int i = 0; i < prices.Length; i++)
//{
//    Console.Write(prices[i] + " ");
//}
//Console.WriteLine();
//Console.WriteLine(prices.Length);


#endregion


#region Question 9
//Q9. Write a method bool TryGetPrice(string title, out double price) that returns true and sets
//price to 25.5 if title is "Clean Code", otherwise returns false and sets price to 0. Call it
//and print the price if found

//static bool TryGetPrice(string title, out double price)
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

//string bookTitle = "Clean Code";
//string bookTitle2 = "The Pragmatic Programmer";
//TryGetPrice(bookTitle, out double bookPrice);
//TryGetPrice(bookTitle2, out double bookPrice2);

//Console.WriteLine(bookPrice);
//Console.WriteLine(bookPrice2);

#endregion

#region Question 10
//Q10. Write a method PrintBookInfo(string title, int pages = 300) where pages is optional. Call
//it once with only a title, and once passing both a title and pages.

//static void PrintBookInfo(string title, int pages = 300)
//{
//    Console.WriteLine($"Book title: {title}, Pages: {pages}");
//}

//PrintBookInfo("Clean Code");
//PrintBookInfo("The Pragmatic Programmer", 350);

#endregion

#region Question 11
//Q11. Using the PrintBookInfo method from the question above, call it by naming the
//parameters, passing pages before title

//PrintBookInfo(pages: 400, title: "super gazar");

#endregion

#region Question 12
//Q12. Write a method PrintAllTitles(params string[] titles) that prints each title on its own line.
//Call it with three book titles.

static void PrintAllTitles(params string[] titles)
{
    foreach (string title in titles)
    {
        Console.WriteLine(title);
    }
}

string[] bookTitles = { "Asp.net", "Programmer", "c#" };
PrintAllTitles(bookTitles);
#endregion