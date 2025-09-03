using static Linq_task_2.ListGenerator;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Collections;
using static System.Net.Mime.MediaTypeNames;
using System.Collections.Concurrent;
using System.Diagnostics.Metrics;
using System.Runtime.Intrinsics.X86;

namespace Linq_task_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region LINQ - Element Operators
            #region 1
            // 1.Get first Product out of Stock
            //var r = ProductList.Where(p => p.UnitsInStock == 0).FirstOrDefault();
            //Console.WriteLine(r);
            #endregion
            #region 2
            //2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            //var r = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(r);
            #endregion
            #region 3 
            //3. Retrieve the second number greater than 5 
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var r = Arr.Where(arr => arr > 5).Skip(2).FirstOrDefault();
            //Console.WriteLine(r);
            #endregion
            #endregion

            #region LINQ - Aggregate Operators
            #region 1
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var r = Arr.Where(n => n % 2 == 0).Count();
            //Console.WriteLine(r); 
            #endregion

            #region 2
            //2. Return a list of customers and how many orders each has.
            //var r = CustomerList
            //   .Select(c => new
            //   {
            //       CustomerName = c.CustomerName,
            //       OrderCount = c.Orders.Count()
            //   });
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 3
            //3. Return a list of categories and how many products each has
            //var r = ProductList.Select(c => new { Category = c.Category, Count = c.ProductID });
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4 
            //4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var r = Arr.Sum();
            //Console.WriteLine(r);
            #endregion

            #region 5
            //string[] file = File.ReadAllLines("dictionary_english.Txt");
            //var r = file.Sum(w => w.Length);
            //Console.WriteLine(r);
            #endregion

            #region 6
            //string []file = File.ReadAllLines("dictionary_english.Txt");
            //var r = file.Min(p => p.Length);
            //Console.WriteLine(r);


            #endregion

            #region 7
            //7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var file = File.ReadAllLines("dictionary_english.txt");
            //var r = file.Max(p => p.Length);
            //Console.WriteLine(r);
            #endregion

            #region 8
            //8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).
            //var file = File.ReadAllLines("dictionary_english.txt");
            //var r = file.Average(p => p.Length);
            //Console.WriteLine(r);
            #endregion

            #region 9
            ////9. Get the total units in stock for each product category.
            //var r = from p in ProductList
            //        group p by p.Category
            //        into ProductGroup
            //        select new
            //        {
            //            Category = ProductGroup.Key,
            //            TotalUnitsInStock = ProductGroup.Sum(p => p.UnitsInStock)
            //        };
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion

            #region 10

            #region Fluent Synatx 
            //var r = ProductList.GroupBy(p => p.Category).Select(g => g.MinBy(p => p.UnitPrice));
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion
            #region Query Synatx 
            //var r = from p in ProductList
            //        group p by p.Category
            //        into ProductGroup
            //        select new
            //        {
            //            Category = ProductGroup.Key,
            //            CheapestProduct = ProductGroup.MinBy(p => p.UnitPrice)
            //        };

            #endregion
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 11
            //11. Get the products with the cheapest price in each category (Use Let)
            //var r = from p in ProductList
            //            group p by p.Category into g
            //            let minPrice = g.Min(x => x.UnitPrice)
            //            select new
            //            {
            //                Category = g.Key,
            //                CheapestProducts = g.Where(x => x.UnitPrice == minPrice)
            //            };
            //foreach (var group in r)
            //{
            //    Console.WriteLine($"Category: {group.Category}");
            //    foreach (var product in group.CheapestProducts)
            //    {
            //        Console.WriteLine($"Product: {product.ProductName}, Price: {product.UnitPrice}");
            //    }
            //}
            #endregion

            #region 12
            //12. Get the most expensive price among each category's products.
            #region Fluent
            //var r = ProductList.GroupBy(p => p.Category).Select(g => g.MaxBy(p => p.UnitPrice));
            //foreach (var item in r)
            //{
            //    Console.WriteLine($"Category Name=  {item.Category}  Max item in this Category = {item.UnitPrice}");
            //}
            #endregion
            #region Query 
            //var r = from p in ProductList
            //        group p by p.Category
            //        into ProductGroup
            //        select new
            //        {
            //            Category = ProductGroup.Key,
            //            MostExpensiveProduct = ProductGroup.MaxBy(p => p.UnitPrice)
            //        };
            //foreach (var item in r)
            //{
            //    Console.WriteLine($"Category Name=  {item.Category} , Max item in this Category = {item.MostExpensiveProduct.UnitPrice}");
            //}
            #endregion
            #endregion

            #region 13
            //13. Get the products with the most expensive price in each category.
            #region Fluent
            //var r = ProductList.GroupBy(p => p.Category).Select(g => g.MaxBy(p => p.UnitPrice));
            //foreach (var item in r)
            //{
            //    Console.WriteLine($"Category Name=  {item.Category}  , Product name = {item.ProductName}  , Max item in this Category = {item.UnitPrice}");
            //}
            #endregion
            #region Query 
            //var r = from p in ProductList
            //        group p by p.Category
            //        into ProductGroup
            //        select new
            //        {
            //            Category = ProductGroup.Key,
            //            MostExpensiveProduct = ProductGroup.MaxBy(p => p.UnitPrice)
            //        };
            //foreach (var item in r)
            //{
            //    Console.WriteLine($"Category Name=  {item.Category} ,  Product name = {item.MostExpensiveProduct.ProductName} , Max item in this Category = {item.MostExpensiveProduct.UnitPrice}");
            //}
            #endregion
            #endregion

            #region 14 
            //var r = ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    AvgPrice = g.Average(p => p.UnitPrice)
            //});
            //foreach (var item in r)
            //{
            //    Console.WriteLine($"Category Name=  {item.Category}  ,Avg in this Category = {item.AvgPrice}");
            //}
            #endregion
            #endregion

            #region LINQ - Set Operators

            #region 1
            //1. Find the unique Category names from Product List
            //var r = ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //}  
            #endregion
            #region 2

            //2. Produce a Sequence containing the unique first letter from both product and customer names.

            //var r = ProductList
            //  .Select(p => p.ProductName[0])             
            //  .Union(CustomerList.Select(c => c.CustomerName[0])) 
            //  .Distinct();

            //foreach (var item in r)
            //{
            //    Console.WriteLine(item);
            //} 
            #endregion
            #region 3
            //3. Create one sequence that contains the common first letter from both product and customer names.
            //var r= ProductList.Select(p=>p.ProductName[0])
            //    .Intersect(CustomerList.Select(c => c.CustomerName[0]));
            #endregion
            #region 4
            //4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            //var r = ProductList.Select(p => p.ProductName[0]).Except(CustomerList.Select(c => c.CustomerName[0])); 
            #endregion
            #region 5
            //5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates

            //       var r = ProductList
            //.Select(p => p.ProductName.Substring(p.ProductName.Length - 3))   // آخر 3 حروف من اسم المنتج
            //.Concat(CustomerList.Select(c => c.CustomerName.Substring(c.CustomerName.Length - 3))); // آخر 3 حروف من اسم العميل

            //       foreach (var item in r)
            //       {
            //           Console.WriteLine(item);
            //       }

            #endregion
            #endregion

            #region LINQ - Quantifiers
            #region 1
            //1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            //var file = File.ReadAllLines("dictionary_english.Txt");
            //var r = file.Count(s => s.Contains("ei"));
            //Console.WriteLine(r);
            #endregion
            #region 2
            //2. Return a grouped a list of products only for categories that have at least one product that is out of stock.
            //var r = ProductList.GroupBy(p => p.Category).Where(g => g.Count(p => p.UnitsInStock == 0)>0); ;
            //foreach (var group in r)
            //{
            //    foreach (var prod in group)
            //    {
            //        Console.WriteLine(prod);
            //    }
            //}
            #endregion
            #region 3
            //3.Return a grouped a list of products only for categories that have all of their products in stock.
            //var r = ProductList.GroupBy(p => p.Category).Where(g => g.Count(p => p.UnitsInStock > 0) > 0); ;
            //foreach (var group in r)
            //{
            //    foreach (var prod in group)
            //    {
            //        Console.WriteLine(prod);
            //    }
            //}
            #endregion
            #endregion

            #region LINQ – Grouping Operators
            #region 1
            //Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };

            //var r = numbers.GroupBy(n => n % 5);
            //foreach (var group in r)
            //{
            //    Console.WriteLine($"Numbers with a remainder of 0 divided by 5 {group.Key}");

            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item);
            //    }
            //}
            #endregion
            #region 2
            // Uses group by to partition a list of words by their first letter.
            //Use dictionary_english.txt for Input

            //var file = File.ReadAllLines("dictionary_english.txt");
            //var r = file.GroupBy(f => f[0]);
            //foreach (var group in r)
            //{
            //    Console.WriteLine($"Letters => {group.Key}");
            //    foreach (var item in group)
            //    {
            //        Console.WriteLine(item);
            //    }
            // }
            #endregion
            #region 3
            //Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            //string[] Arr = { "from", "salt", "earn", "last", "near", "form" };

            //var groups = Arr.GroupBy(word => word, new Custom_Comparer());

            //foreach (var group in groups)
            //{
            //    Console.WriteLine($"Group: {string.Join(", ", group)}");
            //}
            #endregion
            #endregion


        }
    }
}
