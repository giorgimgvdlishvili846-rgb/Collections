using System;
using System.Collections.Generic;

namespace Homework8
{
    class Program
    {
        static void Main(string[] args)
        {
            Dictionary<string, double> myProducts = new Dictionary<string, double>()
            {
                {"egg", 5},
                {"tomato", 6},
                {"milk", 7},
                {"shawarma", 8},
                {"kabab", 9}
            };
            
            double sum = 0;
            Console.WriteLine("Write 'checkout' to finish.");
            
            while (true)
            {
                Console.Write("Please enter a product name: ");
                string name = Console.ReadLine(); // .ToLower() კარგი იქნება, რომ "Egg"-ზეც იმუშაოს

                // 1. ჯერ ვამოწმებთ, ხომ არ უნდა გამოსვლა
                if (name == "checkout")
                {
                    break;
                }
                // 2. თუ გამოსვლა არ უნდა, ვამოწმებთ არსებობს თუ არა პროდუქტი
                else if (myProducts.ContainsKey(name))
                {
                    sum += myProducts[name];
                    Console.WriteLine($"Added {name} for {myProducts[name]} GEL.");
                }
                // 3. თუ არც "checkout" არის და არც ლექსიკონშია, მაშინ პროდუქტი არ არსებობს
                else
                {
                    Console.WriteLine("Product not found, try again.");
                }
            }

            // ზედმეტი ფიგურული ფრჩხილები მოვაშორეთ ბოლოში
            Console.WriteLine($"Total: {sum} GEL");
        }
    }
}