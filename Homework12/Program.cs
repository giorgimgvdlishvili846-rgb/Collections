namespace Homework12;

class Program
{
    static void Main(string[] args)
    {
      List<string> input =new List<string>
      {
          "Ivan",
          "maradona",
          "pele",
          "ronaldo",
          "baggio",
          "messi",
      };
      var filteredInput = input.Where(x => x.Length>4);
      Console.WriteLine(string.Join(" ", filteredInput));
      
    }
}