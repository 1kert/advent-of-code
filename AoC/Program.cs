namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        List<(long, long)> ranges = [];
        
        for (string? line = Console.ReadLine(); line is not null; line = Console.ReadLine())
        {
            if (line == "") break;
            string[] split = line.Split("-");
            long left = long.Parse(split[0]);
            long right = long.Parse(split[1]);
            ranges.Add((left, right));
        }

        int count = 0;
        for (string? line = Console.ReadLine(); line is not null; line = Console.ReadLine())
        {
            long num = long.Parse(line);
            foreach (var range in ranges)
            {
                if (num >= range.Item1 && num <= range.Item2)
                {
                    count++;
                    break;
                }
            }
        }

        Console.WriteLine(count);
    }
}