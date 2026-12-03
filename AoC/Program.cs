namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("input"));
        List<char> colors = ['r', 'o', 'y', 'g', 'b', 'v'];
        char currentColor = 'r';

        int total = 0;
        foreach (char c in Console.ReadLine()!)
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