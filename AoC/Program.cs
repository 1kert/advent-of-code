namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        
        List<long[]> nums = [];
        string[] symbols = [];
        
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
        {
            string[] split = line.Split(" ", StringSplitOptions.RemoveEmptyEntries);
            if (!long.TryParse(split[0], out long _))
            {
                symbols = split;
                break;
            }
            
            nums.Add(split.Select(long.Parse).ToArray());
        }

        long sum = 0;
        for (int col = 0; col < nums[0].Length; col++)
        {
            bool isAdd = symbols[col] == "+";
            long ans = isAdd ? 0 : 1;
            for (int row = 0; row < nums.Count; row++)
            {
                if (isAdd) ans += nums[row][col];
                else ans *= nums[row][col];
            }

            sum += ans;
        }

        Console.WriteLine(sum);
    }
}