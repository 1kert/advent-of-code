namespace AoC;

class Program
{
    static bool CanMove(List<string> grid, int x, int y)
    {
        int count = 0;
        for (int dy = -1; dy <= 1; dy++)
        {
            if (y + dy < 0 || y + dy >= grid.Count) continue;
            for (int dx = -1; dx <= 1; dx++)
            {
                if (x + dx < 0 || x + dx >= grid[0].Length) continue;
                if (dy == 0 && dx == 0) continue;

                if (grid[y + dy][x + dx] == '@')
                {
                    if (++count == 4) return false;
                }
            }
        }
        return true;
    }
    
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));

        List<string> grid = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            grid.Add(line);
        
        int rows = grid.Count;
        int cols = grid[0].Length;

        int count = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (grid[row][col] != '@') continue;
                if (CanMove(grid, col, row)) count++;
            }
        }

        Console.WriteLine(count);
    }
}