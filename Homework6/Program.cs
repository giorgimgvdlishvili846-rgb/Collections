namespace Homework6;

class Program
{
    static void Main(string[] args)
    {
        List<int> myList = new List<int> { 1, 2, 3, 1, 2, 3, 4, 11 ,13};
        //delete dublicates
      for(int i = 0;i<myList.Count/2;i++)
        {
            myList.RemoveAt(i);
            
        }

        foreach (int i in myList)
        {
            Console.WriteLine(i);
        }
        {
            
        }
        
        
    }
}