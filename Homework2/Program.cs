namespace Homework2;

class Program
{
    static void Main(string[] args)
    {
        int[] myarray = {3,4,5,6,7,8,9,10};
        for (int i = 0; i < myarray.Length; i++)
        {
            if (myarray[i] % 2 == 0)
            {
               myarray[i] = 0;
            }
        }
        for (int i = 0; i < myarray.Length; i++)        {
            Console.Write(myarray[i] + " ");
        }
        
    }
}