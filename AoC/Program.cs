namespace AoC;

class Program
{
    static int PathsToMax(List<int[]> grid, int xStart, int yStart)
    {
        // dfs from curr to 9
        // only +1
        // count each 9 access
        HashSet<(int, int)> visited = [];
        Stack<(int, int)> stack = [];
        stack.Push((xStart, yStart));
        int count = 0;
        while (stack.Count > 0)
        {
            (int, int) current = stack.Pop();
            int currentNum = grid[current.Item2][current.Item1];
            visited.Add(current);
            if (currentNum == 9) count++;
            
            (int, int) left = (current.Item1 - 1, current.Item2);
            (int, int) right = (current.Item1 + 1, current.Item2);
            (int, int) up = (current.Item1, current.Item2 - 1);
            (int, int) down = (current.Item1, current.Item2 + 1);
            if (CanMove(current, left)) stack.Push(left);
            if (CanMove(current, up)) stack.Push(up);
            if (CanMove(current, right)) stack.Push(right);
            if (CanMove(current, down)) stack.Push(down);
        }

        return count;

        bool CanMove((int, int) current, (int, int) move)
        {
            if (move.Item1 < 0 || move.Item1 >= grid[0].Length) return false;
            if (move.Item2 < 0 || move.Item2 >= grid.Count) return false;
            if (visited.Contains(move)) return false;
            int currentNum = grid[current.Item2][current.Item1];
            int moveNum = grid[move.Item2][move.Item1];
            return currentNum + 1 == moveNum;
        }
    }
    
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        
        List<int[]> grid = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            grid.Add(line.ToCharArray().Select(x => x - '0').ToArray());

        int count = 0;
        for (int y = 0; y < grid.Count; y++)
        {
            for (int x = 0; x < grid[y].Length; x++)
            {
                if (grid[y][x] != 0) continue;
                count += PathsToMax(grid, x, y);
            }
        }

        Console.WriteLine(count);
    }
}