namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("input"));
        List<char> colors = ['r', 'o', 'y', 'g', 'b', 'v'];
        List<char> rColors = ['r', 'v', 'b', 'g', 'y', 'o'];
        rColors.Reverse();
        char currentColor = 'r';
        List<char> command = [.. Console.ReadLine()!.OrderByDescending(rColors.IndexOf)];

        Console.WriteLine($"command: {string.Join("", command)}");
        int total = 0;
        foreach (char c in command)
        {
            int cIndex = colors.IndexOf(c);
            int currentIndex = colors.IndexOf(currentColor);
            int diff = cIndex - currentIndex;
            if (diff <= 0) diff += colors.Count;
            total += diff;
            currentColor = c;
        }

        Console.WriteLine($"total: {total}");
    }
}