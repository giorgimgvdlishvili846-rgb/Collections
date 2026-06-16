namespace Homework4;

class Program
{
    static void Main(string[] args)
    {
        int[] myarray = { 1, 2, 3, 4, 5, 6, 7, 8, };
        for (int i = 0; i < myarray.Length / 2; i++)
        {
            (myarray[i], myarray[myarray.Length - 1 - i]) = (myarray[myarray.Length - 1 - i], myarray[i]);
        }

        for (int i = 0; i < myarray.Length; i++)
        {
            Console.Write(myarray[i] + " ");
        }


    }
}
