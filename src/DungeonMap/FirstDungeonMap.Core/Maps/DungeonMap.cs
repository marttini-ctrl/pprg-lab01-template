namespace FirstDungeonMap.Core.Maps;

public static class DungeonMap
{
    public static char[,] Create(int width, int height)
    {
        char[,] map = new char[height, width];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x ==9 && y ==0)
                {
                        map[y, x] = '>';
                }
               else if (x == 7 && y == 3)
                {
                        map[y, x] = '$';
                }
                else if (x == 8 && y == 3 || x == 3 && y == 5 || x == 8 && y == 2)
                {
                    map[y, x] = '#';
                }
                else if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
                {
                    map[y, x] = '#';
                }
                else 
                {
                    map[y, x] = '.';
                }
            }
        }
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Console.Write(map[y, x]);
            }
            Console.WriteLine();
        }
        return map;
    }

    public static char[,] CreateSample()
    {
        char[,] map = Create(12, 7);
        map[1, 10] = '>';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[4, 8] = '$';
        return map;
    }

    public static bool IsInside(char[,] map, int x, int y)
    {
        // TODO: sprawdź cztery granice przed odczytem map[y, x].
        return false;
    }

    public static bool IsWalkable(char[,] map, int x, int y)
    {
        // TODO: pole jest dostępne, gdy leży na mapie i nie jest ścianą.
        return false;
    }

    public static int CountSymbol(char[,] map, char symbol)
    {
        // TODO: policz wystąpienia symbolu na całej mapie.
        return 0;
    }

    public static bool TryFindSymbol(char[,] map, char symbol, out int foundX, out int foundY)
    {
        // TODO: zwróć współrzędne pierwszego wystąpienia.
        foundX = -1;
        foundY = -1;
        return false;
    }
}
