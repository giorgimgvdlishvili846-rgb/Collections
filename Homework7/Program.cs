namespace Homework7;

class Program
{
    static void Main(string[] args)
    {
       Dictionary<string, int> myDict = new Dictionary<string, int>()
       {
           {"gio", 123},
           {"dato", 234},
           {"mes", 456},
           {"sandro", 567},
           {"giorgi", 678}
       };
       
       Console.WriteLine("Enter Name to get Number:");
       string name = Console.ReadLine();
       if (myDict.ContainsKey(name))
       {
           Console.WriteLine("Name: " + myDict[name]);
       }
       else
       {
           Console.WriteLine("Name: " + "Not Found");
       }
    }
}