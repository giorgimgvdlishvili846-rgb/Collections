using System;

namespace Homework3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter Array length: ");
            int myArray = int.Parse(Console.ReadLine());
            
            int[] array = new int[myArray];
            for (int i = 0; i < myArray; i++)
            {
                Console.Write($"Enter element {i}: ");
                array[i] = int.Parse(Console.ReadLine());
            }

            // სწორია: გადავცემთ მასივს (array) და არა მის ზომას (myArray)
            int min = findMin(array);
            int max = findmax(array);

            // შედეგების ბეჭდვა, რომ დავინახოთ მუშაობს თუ არა
            Console.WriteLine($"\nMinimum: {min}");
            Console.WriteLine($"Maximum: {max}");
        }

        static int findMin(int[] inputArray)
        {
            int min = inputArray[0];
            for (int i = 0; i < inputArray.Length; i++)
            {
                if (inputArray[i] < min)
                {
                    min = inputArray[i];
                }
            }
            return min; // ეს აკლდა! ვუბრუნებთ შედეგს Main-ს
        }

        static int findmax(int[] inputArray)
        {
            int max = inputArray[0];
            for (int i = 0; i < inputArray.Length; i++)
            {
                if (inputArray[i] > max)
                {
                    max = inputArray[i];
                }
            }
            return max; // ეს აკლდა! ვუბრუნებთ შედეგს Main-ს
        }
    }
}