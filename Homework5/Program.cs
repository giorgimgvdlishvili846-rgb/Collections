using System;
using System.Collections.Generic; // ეს აუცილებელია List-ისთვის

namespace Homework5
{
    class Program
    {
        static void Main(string[] args)
        {
            List<string> myList = new List<string>();
            Console.WriteLine("Enter strings (type 'exit' to finish):");
            
            while (true)
            {
                Console.Write("Enter string: ");
                string stringstoadd = Console.ReadLine();
                
                if (stringstoadd.ToLower() == "exit") // ToLower() დააზღვევს, რომ "Exit"-მაც იმუშაოს
                {
                    break;
                }
                else
                {
                    myList.Add(stringstoadd);
                }
            }

            // ეს ხაზი სწორად გიწერია, ის ანბანზე ასორტირებს სიას
            myList.Sort();

            Console.WriteLine("\nSorted list alphabetically:");
            
            // შესწორება: სიის დაბეჭდვა სათითაოდ, ციკლის საშუალებით
            foreach (string item in myList)
            {
                Console.WriteLine(item);
            }
        }
    }
}