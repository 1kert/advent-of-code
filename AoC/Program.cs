namespace AoC;

class Program
{
    static int DistanceToNextSymbol(string line, int pos)
    {
        int distance = 0;
        for (int i = pos + 1; i <= line.Length; i++)
        {
            if (i == line.Length)
            {
                distance++;
                break;
            }
            if (line[i] != ' ') break;
            distance++;
        }
        return distance;
    }
    
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        List<string> lines = [];
        
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            lines.Add(line);

        int pos = 0;
        long sum = 0;
        while (pos < lines[0].Length)
        {
            int distance = DistanceToNextSymbol(lines[^1], pos) - 1 + pos;
            bool isAdd = lines[^1][pos] == '+';
            long ans = isAdd ? 0 : 1;
            
            for (; pos <= distance; pos++)
            {
                long num = 0;
                for (int y = 0; y < lines.Count - 1; y++)
                {
                    char c = lines[y][pos];
                    if (c == ' ') continue;
                    num = num * 10 + lines[y][pos] - '0';
                }

                if (isAdd) ans += num;
                else ans *= num;
            }
            pos++;
            sum += ans;
        }

        Console.WriteLine(sum);
    }
}