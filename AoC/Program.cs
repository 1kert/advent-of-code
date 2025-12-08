namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));

        List<int[]> nodes = [];
        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
            nodes.Add(line.Split(',').Select(int.Parse).ToArray());

        List<(int, int, double)> edges = [];
        for (int i = 0; i < nodes.Count; i++)
        {
            for (int j = i + 1; j < nodes.Count; j++)
            {
                double distance = Math.Sqrt(
                    Math.Pow(nodes[i][0] - nodes[j][0], 2)
                    + Math.Pow(nodes[i][1] - nodes[j][1], 2)
                    + Math.Pow(nodes[i][2] - nodes[j][2], 2)
                );
                edges.Add((i, j, distance));
            }
        }
        edges.Sort((a, b) => a.Item3.CompareTo(b.Item3));
        var components = Enumerable.Range(0, nodes.Count)
            .Select(x => new HashSet<int>{ x }).ToList();
        
        foreach ((int node1, int node2, double _) in edges.Take(1000))
        {
            int hashSet1 = -1;
            int hashSet2 = -1;
            for (int i = 0; i < components.Count; i++)
            {
                if (components[i].Contains(node1)) hashSet1 = i;
                if (components[i].Contains(node2)) hashSet2 = i;
            }
            
            if (hashSet1 == hashSet2) continue;
            foreach(var node in components[hashSet1])
                components[hashSet2].Add(node);
            components.RemoveAt(hashSet1);
        }

        components.Sort((a, b) => b.Count.CompareTo(a.Count));
        Console.WriteLine(components.Take(3).Select(x => x.Count).Aggregate((x, y) => x * y));
    }
}