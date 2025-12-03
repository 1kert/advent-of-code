namespace AoC;

class Program
{
    static void Main(string[] args)
    {
        Console.SetIn(new StreamReader("inputR"));
        long sum = 0;

        for (string? line = Console.ReadLine(); line != null; line = Console.ReadLine())
        {
            int leftPos = line.Length - 2;
            int rightPos = line.Length - 1;
            int leftLargest = line[leftPos] - '0';
            int rightLargest = line[rightPos] - '0';
            
            for (int i = line.Length - 2; i >= 0; i--)
            {
                int left = line[i] - '0';
                if (left < leftLargest) continue;
                leftLargest = left;
                leftPos = i;
            }

            for (int i = leftPos + 1; i < line.Length; i++)
            {
                int right = line[i] - '0';
                if (right > rightLargest) rightLargest = right;
            }

            sum += leftLargest * 10 + rightLargest;
        }

        Console.WriteLine(sum);
    }
}