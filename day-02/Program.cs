
class Program
{
    static readonly char[] COLORS = { 'r', 'o', 'y', 'g', 'b', 'v' };
    static readonly char[] COLORS_MAX = { 'r', 'v', 'b', 'g', 'y', 'o' };

    /**
     * Entry point of the program.
     */
    static void Main(string[] args)
    {
      int distance = 0;
      char current = 'r';
      Dictionary<char, int> colorCounts = COLORS.ToDictionary(c => c, c => 0);
      foreach (var c in ReadColors())
      {
        distance += Distance(current, c);
        colorCounts[c]++;
        current = c;
      }
      Console.WriteLine("Distance: {0}", distance);
      int maxDistance = 0;
      char lastColor = 'r';
      foreach (var c in COLORS_MAX)
      {
        var count = colorCounts[c];
        if (count == 0) continue;
        maxDistance += ((count - 1) * COLORS.Length) + Distance(lastColor, c);
        lastColor = c;
      }
      Console.WriteLine("Max distance: {0}", maxDistance);
    }

    static int Distance(char from, char to)
    {
      if (Array.IndexOf(COLORS, from) < Array.IndexOf(COLORS, to))
      {
        return Array.IndexOf(COLORS, to) - Array.IndexOf(COLORS, from);
      }
      else
      {
        return COLORS.Length - Array.IndexOf(COLORS, from) + Array.IndexOf(COLORS, to);
      }
    }

    /**
     * Reads colors from the console until an empty line is entered.
     */
    static IEnumerable<char> ReadColors()
    {
        while (Console.ReadLine() is string l)
        {
            foreach (var c in l)
            {
                if (COLORS.Contains(c)) yield return c;
            }
        }
    }
}
