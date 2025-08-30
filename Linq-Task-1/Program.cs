
using static Linq_Task_1.ListGenerator;
using static Linq_Task_1.Customer;
using System.Threading;
using System.Collections.Generic;
using System.Linq;
namespace Linq_Task_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators


            #region 1
            //1. Get first Product out of Stock 
            //var First_Element = ProductList.Where(p => p.UnitsInStock == 0).Take(1).First();
            //Console.WriteLine(First_Element); 
            #endregion

            #region 2
            //2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var r = ProductList.Where((p) => p.UnitPrice > 1000M);

            //var product = ProductList.FirstOrDefault(p => p.UnitPrice > 1000M);

            //if (product == null)
            //{
            //    Console.WriteLine("No element found");
            //}
            //else
            //{
            //    Console.WriteLine(product);
            //} 
            #endregion

            #region 3
            //3. Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var r2 = Arr.Where((a) => a > 5).Skip(1).First();
            //Console.WriteLine(r2);


            #endregion
            #endregion

            #region LINQ - Aggregate Operators
            #region 1
            //1. Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var r = Arr.Where((a) => a % 2 == 1).Count();
            //Console.WriteLine(r); 
            #endregion
            #region 2
            //2. Return a list of customers and how many orders each has.

            //var r = CustomerList.Select(c => new
            // {
            //     CustomerName = c.CustomerName,
            //     OrdersCount = c.Orders.Count()
            // });

            //foreach (var item in r)
            //{
            //    Console.WriteLine($"{item.CustomerName} has {item.OrdersCount} orders.");
            //}


            #endregion
            #region 3
            //3. Return a list of categories and how many products each has
            //var r = ProductList.Select(p => new
            //{
            //    CategoryName =p.Category,
            //    ProductCount =   p.ProductID.Count()
            //}); 
            #endregion
            #region 4
            // 4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var r = Arr.Sum();
            //Console.WriteLine(r);

            #endregion
            #region 5 => 8 
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            #region 5

            //int totalChars = words.Sum(w => w.Length);
            //Console.WriteLine($"Total characters: {totalChars}");

            #endregion
            #region 6 
            //int minLength = words.Min(w => w.Length);
            //Console.WriteLine($"Shortest word length: {minLength}");
            #endregion
            #region 7 
            //int maxLength = words.Max(w => w.Length);
            //Console.WriteLine($"Longest word length: {maxLength}");


            #endregion
            #region 8
            //double avgLength = words.Average(w => w.Length);
            //Console.WriteLine($"Average word length: {avgLength}");

            #endregion
            #endregion


            #endregion


            #region LINQ - Ordering Operators 
            #region 1
            //1.Sort a list of products by name
            //var r = ProductList.OrderBy(p => p.ProductName);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 2
            ////2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //Array.Sort(Arr);
            //foreach (var item in Arr)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #region 3
            //3. Sort a list of products by units in stock from highest to lowest.
            //var r1 = ProductList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in r1)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 4
            //4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            //var r = Arr.OrderBy(s => s.Length).ThenBy(s => s);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 5
            //           5.Sort first by-word length and then by a case -insensitive sort of the words in an array.
            //  string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var r = Arr.OrderBy(s => s.Length).ThenBy(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in r)
            //{
            //    Console.WriteLine();
            //} 
            #endregion
            #region 6
            //6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var r = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 7 
            // 7.Sort first by-word length and then by a case -insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var r = Arr.OrderBy(s => s.Length).ThenByDescending(s => s, StringComparer.OrdinalIgnoreCase);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 8
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr
            //    .Where(word => word.Length > 1 && word[1] == 'i')   
            //    .Reverse()                                         
            //    .ToList();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region MyRegion


            #endregion
            #endregion

            #region LINQ – Transformation Operators 
            #region 1
            //. Return a sequence of just the names of a list of products.
            //var r = ProductList.Select(p => p.ProductName);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 2

            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var query = from w in words
            //            select new
            //            {
            //                Upper = w.ToUpper(),
            //                Lower = w.ToLower()
            //            };

            //foreach (var item in query)
            //{
            //    Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
            //}
            #endregion
            #region 3 
            //3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var r = ProductList.Select(p => new { p.ProductID, p.ProductName, New_Price = p.UnitPrice });
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion
            #region 4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((value, index) => new
            //{
            //    Number = value,
            //    InPlace = (value == index)
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Number}: {item.InPlace}");
            //}
            #endregion
            #region 5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result = from a in numbersA
            //             from b in numbersB
            //             where a < b
            //             select new { a, b };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.a} is less than {item.b}");
            //}
            #endregion
            #region 6
            //6. Select all orders where the order total is less than 500.00.
            //var r = CustomerList.SelectMany(c => c.Orders).Where(o => o.Total < 500);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region 7
            //Select all orders where the order was made in 1998 or later.
            //var r = CustomerList.SelectMany(c => c.Orders).Where(o => o.OrderDate.Year >= 1998);
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion
            #endregion
        }
    }
}
