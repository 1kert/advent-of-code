namespace AoC;

class Program
{
    static bool CanMove(List<char[]> grid, int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            if (y + dy < 0 || y + dy >= grid.Count) continue;
            for (int dx = -1; dx <= 1; dx++)
            {
                if (x + dx < 0 || x + dx >= grid[0].Length) continue;
                if (dy == 0 && dx == 0) continue;
                if (grid[y + dy][x + dx] != '@') continue;
                if (++count == 4) return false;
            }
        }
        return true;
    }
    
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));

        List<char[]> grid = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            grid.Add(line.ToCharArray());
        
        int rows = grid.Count;
        int cols = grid[0].Length;

        int count = 0;
        int dCount = 0;

        do
        {
            dCount = 0;
            for (int row = 0; row < rows; row++)
            {
                for (int col = 0; col < cols; col++)
                {
                    if (grid[row][col] != '@') continue;
                    if (CanMove(grid, col, row))
                    {
                        dCount++;
                        grid[row][col] = '.';
                    }
                }
            }
            
            count += dCount;
        } while (dCount > 0);

        Console.WriteLine(count);
    }
}