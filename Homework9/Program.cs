namespace Homework9;

class Program
{
    static void Main(string[] args)
    {
        Dictionary<char, int> dictionary = new Dictionary<char, int>();
        Console.WriteLine("Enter a String: ");
        string name = Console.ReadLine();
        foreach (char c in name)
        {
            if (!dictionary.ContainsKey(c))
            {
                dictionary.Add(c, 1);
            }
            else
            {
                dictionary[c] += 1;
            }
        }

     
        foreach (var pair in dictionary)
        {
            Console.WriteLine($"{pair.Key}: {pair.Value}");
        }

    }
}