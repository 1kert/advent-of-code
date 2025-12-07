namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));

        List<string> lines = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            lines.Add(line);

        int count = 0;
        HashSet<(int, int)> visited = [];
        BeamDown(lines[0].IndexOf('S'), 0);
        Console.WriteLine(count);
        return;

        void BeamDown(int x, int y)
        {
            while (y < lines.Count - 1)
            {
                y++;
                if (lines[y][x] != '^') continue;
                if (!visited.Add((x, y))) break;
                count++;
                BeamDown(x - 1, y);
                BeamDown(x + 1, y);
                return;
            }
        }
    }
}