namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("input2"));
        int curr = 50;
        int count = 0;
        for (string? input = Console.ReadLine(); input != null; input = Console.ReadLine())
        {
            int dir = input[0] == 'L' ? -1 : 1;
            int move = int.Parse(input[1..]);
            for (int i = 0; i < move; i++)
            {
                curr += dir;
                curr %= 100;
                if (curr < 0) curr += 100;
                if (curr == 0) count++;
            }
        }
        Console.WriteLine(count);
    }
}