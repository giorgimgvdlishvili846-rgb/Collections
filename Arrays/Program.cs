using System;

namespace Arrays;

class Program
{
    static void Main(string[] args)
    {
        int[] myarray = new int[5];

        // 1) ვწერთ ყველა წევრს
        for (int i = 0; i < myarray.Length; i++)
        {
            Console.Write($"Enter number #{i + 1}: ");
            string? line = Console.ReadLine();
            if (!int.TryParse(line, out myarray[i]))
            {
                Console.WriteLine("Invalid input, using 0.");
                myarray[i] = 0;
            }
        }

        // 2) ვთვლით პროდუქტს ყველა ელემენტზე
        long product = 1;
        for (int j = 0; j < myarray.Length; j++)
        {
            product *= myarray[j];
        }

        Console.WriteLine("The product is: " + product);
    }
}