using System;
using System.Collections.Generic;
using System.Linq; // აუცილებელია LINQ-ისთვის

namespace Homework10
{
    class Program
    {
        static void Main(string[] args)
        {
            List<int> mylist = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            // სუფთა მეთოდების სინტაქსი
            var filterList = mylist.Where(x => x > 5).OrderBy(x => x).ToList();

            // სწორი ბეჭდვა string.Join-ით
            Console.WriteLine(string.Join(", ", filterList)); 
        }
    }
}