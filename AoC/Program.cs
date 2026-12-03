namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));

        Dictionary<int, int> dict = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
        {
            int num = int.Parse(line);
            dict.TryAdd(num, 0);
            dict[num]++;
        }

        long sum = 1;
        foreach (var pair in dict.OrderByDescending(x => x.Value).Take(3))
        {
            Console.WriteLine($"key: {pair.Key}, value: {pair.Value}");
            sum *= pair.Key;
        }

        Console.WriteLine(sum);
    }
}