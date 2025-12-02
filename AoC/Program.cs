using System.Text.RegularExpressions;

namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        string[] ranges = Console.ReadLine()!.Split(',');
        long sum = 0;

        foreach (string range in ranges)
        {
            string[] split = range.Split('-');
            long start = long.Parse(split[0]);
            long end = long.Parse(split[1]);

            for (long i = start; i <= end; i++)
            {
                string numStr = i.ToString();
                string subStr = "";
                bool patternExists = false;
                for (int j = 0; j < numStr.Length / 2; j++)
                {
                    subStr += numStr[j].ToString();
                    if (!new Regex($"^({subStr}){{2,}}$").IsMatch(numStr)) continue;
                    patternExists = true;
                    break;
                }
                
                if (patternExists)
                {
                    sum += long.Parse(numStr);
                }
            }
        }

        Console.WriteLine(sum);
    }
}