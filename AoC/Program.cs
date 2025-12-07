namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));

        List<string> lines = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            lines.Add(line);

        Dictionary<(int, int), long> beams = [];
        Console.WriteLine(BeamDown(lines[0].IndexOf('S'), 0));
        return;
        
        long BeamDown(int x, int y)
        {
            while (y++ < lines.Count - 1)
            {
                if (lines[y][x] != '^') continue;
                if (beams.TryGetValue((x, y), out var beam)) return beam;
                long left = BeamDown(x - 1, y);
                long right = BeamDown(x + 1, y);
                beams[(x, y)] = left + right;
                return left + right;
            }

            return 1;
        }
    }
}