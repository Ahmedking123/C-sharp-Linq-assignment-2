using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks.Dataflow;
using C_sharp_Linq_assignment__2.Models;
using LINQ.DataSources;
using static LINQ.DataSources.Source;

namespace C_sharp_Linq_assignment__2
{
    internal static class Solution
    {
        public static void q1()
        {
            var result = ProductList.OrderByDescending(p => p.UnitPrice).Take(3);

            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q2()
        {
            var result = ProductList.Skip(5).Take(5);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q3()
        {
            var result = ProductList.OrderBy(x => x.UnitPrice).TakeWhile(x => x.UnitPrice < 25);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q4()
        {
            var result = ProductList.Where(x => x.Category == "Seafood").All(x => x.UnitsInStock > 1);
            Console.WriteLine(result);
        }
        public static void Q5()
        {
            int[] ids = { 3, 9, 13, 18 };
            var result = ids.Contains(9);
        }
        public static void Q6()
        {
            var result = ProductList.GroupBy(x => x.Category);
            foreach (var group in result)
            {
                Console.WriteLine($"Category: {group.Key}");
                Console.WriteLine($"  Count: {group.Count()}");
            }
        }
        public static void Q7()
        {
            var result = ProductList.GroupBy(x => x.Category);
            foreach (var group in result)
            {
                Console.WriteLine($"Category: {group.Key}");
                foreach (var product in group)
                {
                    Console.WriteLine($"  {product.ProductName}");
                }
            }
        }
        public  static void Q8()
        {
            var result = ProductList.GroupBy(x => x.Category).Where(g => g.Count() > 3);

        }
        public static void Q9()
        {
            var result = from p in CustomerList
                         group p by p.Country into g
                         select new { Country = g.Key, Count = g.Count() ,TotalOrderValue = g.Sum(x => x.Orders.Sum(o => o.Total)) };

        }
        public static void Q10()
        {
            var result = ProductList.Sum(x => x.UnitsInStock);
            Console.WriteLine(result);
        }
        public static void Q11()
        {
            var max = ProductList.MaxBy(p => p.UnitPrice);
            Console.WriteLine(max);

            var min = ProductList.MinBy(p => p.UnitPrice);
            Console.WriteLine(min);
        }
        public static void Q12()
        {
            var result = ProductList.DistinctBy(p => p.Category);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q13()
        {
            int[] setA = {1,3,5,7,9,11};
            int[] setB = {3,6,9,12,15,13};

            var result = setA.Except(setB);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q14()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy"};

            var result = list1.Intersect(list2, StringComparer.OrdinalIgnoreCase);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q15()
        {
            Dictionary<int, Product> productDictionary = ProductList.ToDictionary(p => p.ProductID, p => p);
            var result = productDictionary.FirstOrDefault(p => p.Key == 18);
            Console.WriteLine(result.Value);
        }
        public static void Q16()
        {
            var result = ProductList.FirstOrDefault(p => p.UnitPrice > 50);
            Console.WriteLine(result);
        }
        public static void Q17()
        {
            var result = ProductList.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(result);
        }
        public static void Q18()
        {
            var result = Enumerable.Range(1,12).Select(x => x * 7);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q19()
        {
            var result = Enumerable.Range(1,30).Where(x => x % 2 == 0);
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q20()
        {
            var result = ProductList.Take(3).Select(x => x.ProductName).Concat(CustomerList.Take(3).Select(x => x.CustomerName));
            foreach (var item in result)
            {
                Console.WriteLine(item);
            }
        }
        public static void Q21()
        {
            var result = ProductList.Zip(CustomerList);
            foreach (var item in result)
            {
                Console.WriteLine($"ProductName: {item.First.ProductName} sold to : {item.Second.CustomerName}");
            }
        }
    }

}
