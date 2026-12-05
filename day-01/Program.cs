class Program
{
    static readonly int COUNT = 3;

    /**
     * Entry point of the program.
     */
    static void Main(string[] args)
    {
        var all = ReadNumbers().GroupBy(n => n).OrderBy(g => g.Count()).Select(g => g.Key).ToArray();
        Console.WriteLine("Top multiplied {1}:", all.TakeLast(COUNT).Aggregate(1, (a, b) => a * b));
        Console.WriteLine("Bottom multiplied {1}:", all.Take(COUNT).Aggregate(1, (a, b) => a * b));
    }

    /**
     * Reads numbers from the console until an empty line is entered.
     */
    static IEnumerable<int> ReadNumbers()
    {
        while (Console.ReadLine() is string l)
        {
            if (int.TryParse(l, out int n)) yield return n;
        }
    }
}
