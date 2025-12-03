namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        long sum = 0;

        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
        {
            int leftWall = -1;
            for (int digits = 12; digits > 0; digits--)
            {
                int leftPos = line.Length - digits;
                long leftLargest = line[leftPos] - '0';
                
                for (int i = leftPos; i > leftWall; i--)
                {
                    long left = line[i] - '0';
                    if (left < leftLargest) continue;
                    leftLargest = left;
                    leftPos = i;
                }
                leftWall = leftPos;
                sum += leftLargest * (long)Math.Pow(10, digits - 1);
            }
        }

        Console.WriteLine(sum);
    }
}