namespace Homework11;

class Program
{
    static void Main(string[] args)
    {
        List<int> StudentScores = new List<int>{
           1,2,3,4,5,6,7,8,9,111,-4
        };
        var  nummberOfStudents = StudentScores.Count;
        Console.WriteLine(nummberOfStudents);
        var maxScore = StudentScores.Max();
        Console.WriteLine(maxScore);
        var averageScore = StudentScores.Average();
        Console.WriteLine(averageScore);
    }
}