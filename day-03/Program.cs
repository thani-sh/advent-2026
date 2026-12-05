/**
 * Represents a map of trees in memory.
 */
class TreeMap
{
  private int _width = 0;
  private int _height = 0;
  private Dictionary<(int, int), bool> _trees = new Dictionary<(int, int), bool>();

  /**
   * Adds a tree to the partial map in memory at the given coordinates.
   */
  public void SetTree(int x, int y)
  {
    _trees[(x, y)] = true;
    _width = Math.Max(_width, x + 1);
    _height = Math.Max(_height, y + 1);
  }

  /**
   * Checks the partial map in memory to see if there is a tree at the given coordinates.
   */
  public bool HasTree(int x, int y)
  {
    return _trees.ContainsKey((x, y));
  }

  /**
   * Returns the width of the partial map in memory.
   */
  public IEnumerable<(int, int)> GetTrees()
  {
    return _trees.Keys;
  }
}

/**
 * Main program class.
 * TODO: later, write a streaming version that only keeps a window
 * of the map in memory, and streams the rest from standard input.
 */
class Program
{
  static readonly char TREE = '#';

  /**
   * Entry point of the program.
   */
  static void Main(string[] args)
  {
    var map = CreateTreeMap();
    var squares = CountTreeSquares(map);
    var diamonds = CountTreeDiamonds(map);
    Console.WriteLine("Tree Squares: {0}", squares);
    Console.WriteLine("Tree Diamonds: {0}", diamonds);
    Console.WriteLine("Total: {0}", squares + diamonds);
  }

  /**
   * Counts the number of squares formed by trees in the given map.
   */
  static int CountTreeSquares(TreeMap map)
  {
    int num = 0;
    foreach (var (x1, y1) in map.GetTrees())
    {
      for (int x0 = 0; x0 < x1; x0++)
      {
        if (!map.HasTree(x0, y1)) continue;
        int y0 = y1 - (x1 - x0);
        if (y0 < 0) continue;
        if (map.HasTree(x0, y0) && map.HasTree(x1, y0)) num++;
      }
    }
    return num;
  }

  /**
   * Counts the number of diamonds formed by trees in the given map.
   *  ..N..
   *  W...E
   *  ..S..
   */
  static int CountTreeDiamonds(TreeMap map)
  {
    int num = 0;
    foreach (var (sx, sy) in map.GetTrees())
    {
      for (int wx = 0; wx < sx; wx++)
      {
        for (int wy = 0; wy < sy; wy++)
        {
          if (!map.HasTree(wx, wy)) continue;
          int ex = sx + (sy - wy);
          int ey = sy - (sx - wx);
          if (!map.HasTree(ex, ey)) continue;
          int nx = wx + (sy - wy);
          int ny = wy - (sx - wx);
          if (!map.HasTree(nx, ny)) continue;
          num++;
        }
      }
    }
    return num;
  }

  /**
   * Reads the input from standard input and creates a map of trees in memory.
   */
  static TreeMap CreateTreeMap()
  {
    var map = new TreeMap();
    int x = 0, y = 0;
    while (Console.ReadLine() is string l)
    {
      foreach (var c in l)
      {
        if (c == TREE) map.SetTree(x, y);
        x = x + 1;
      }
      x = 0;
      y = y + 1;
    }
    return map;
  }
}
