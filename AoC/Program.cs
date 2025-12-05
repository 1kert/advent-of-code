using System.Xml.Xsl;

namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        List<(long, long)> ranges = [];

        long count = 0;
        for (string? line = Console.ReadLine(); line is not null; line = Console.ReadLine())
        {
            if (line == "") break;
            string[] split = line.Split("-");
            long left = long.Parse(split[0]);
            long right = long.Parse(split[1]);
            ranges.Add((left, right));
        }
        
        ranges.Sort((a, b) => a.Item1.CompareTo(b.Item1) );
        for (int i = 0; i < ranges.Count; i++)
        {
            (long, long) current = ranges[i];
            if (i == ranges.Count - 1)
            {
                count += current.Item2 - current.Item1 + 1;
                break;
            }
            while (i != ranges.Count - 1)
            {
                // handle last
                (long, long) next = ranges[i + 1];
                if (next.Item1 >= current.Item1 && next.Item1 <= current.Item2)
                {
                    i++;
                    next.Item1 = current.Item1;
                    next.Item2 = Math.Max(current.Item2, next.Item2);
                    current = next;
                    if (i == ranges.Count - 1)
                        count += current.Item2 - current.Item1 + 1;
                    continue;
                }
                
                count += current.Item2 - current.Item1 + 1;
                break;
            }
        }

        Console.WriteLine(count);
    }
}