using FirstDungeonMap.App.UI;
using FirstDungeonMap.Core.Maps;

namespace FirstDungeonMap.App;

public static class Program
{
    private const int PlayerX = 2;
    private const int PlayerY = 2;

    public static void Main()
    {
        Console.WriteLine("=== PIERWSZA MAPA LOCHU ===");
        Console.WriteLine("Wybierz zadanie 1–7:");

        if (!int.TryParse(Console.ReadLine(), out int taskNumber) || taskNumber < 1 || taskNumber > 7)
        {
            Console.WriteLine("Niepoprawny numer zadania.");
            return;
        }

        switch (taskNumber)
        {
            case 1: Task1(); break;
            case 2: Task2(); break;
            case 3: Task3(); break;
            case 4: Task4(); break;
            case 5: Task5(); break;
            case 6: Task6(); break;
            case 7: Task7(); break;
        }
    }

    private static void Task1()
    {
        char[,] map =
        {
            { '#', '#', '#', '#', '#' },
            { '#', '.', '.', '>', '#' },
            { '#', '.', '.', '.', '#' },
            { '#', '#', '#', '#', '#' }
        };
        
        for (int x = 0; x < map.GetLength(0); x++)
        {
            for (int y = 0; y < map.GetLength(1); y++)
            {
                Console.Write(map[x, y]);
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Mapa ma {map.GetLength(0)} wiersze i {map.GetLength(1)} kolumn.");
        Console.WriteLine($"Ilość pól ma mapie: {map.Length}");
        // W przypadku prostokątnej mapy łatwiej zauważyć błąd bo 
        // ilość wierszy i kolumn różnią się od siebie
    }

    private static void Task2()
    {
        const int width = 12;
        const int height = 7;
        char[,] map = new char[height, width];
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (x == 0 || x == width - 1 || y == 0 || y == height - 1)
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
        
    }

    private static void Task3()
    {
        char[,] map = DungeonMap.Create(12, 7);
        map[1, 10] = '>';
        map[4, 8] = '$';
        map[3, 4] = '#';
        map[3, 5] = '#';
        map[3, 6] = '#';

        MapRenderer.Print(map);
        Console.WriteLine("Legenda:");
        Console.WriteLine("# - ściana");
        Console.WriteLine(". - podłoga");
        Console.WriteLine("> - wyjście");
        Console.WriteLine("$ - skarb");

    }

    private static void Task4()
    {
        char[,] map = DungeonMap.CreateSample();

        int playerX = 2;
        int playerY = 2;
        
        MapRenderer.Print(map, playerX, playerY);
        Console.WriteLine(map[playerX, playerY]);

        playerX = 10;
        playerY = 1;
        
        MapRenderer.Print(map, playerX, playerY);
        Console.WriteLine(map[playerX, playerY]);
    }

    private static void Task5()
    {
        char[,] map = DungeonMap.CreateSample();
        int[,] coordinates = { { 2, 2 }, { 0, 0 },{-1, 2},{2, 1},{12, 3}, {3, 7}, {10, 1 }};

        for (int i = 0; i < coordinates.GetLength(0); i++)
        {
            int x = coordinates[i, 0];
            int y = coordinates[i, 1];
            Console.WriteLine($"({x}, {y}) -> wewnątrz: {DungeonMap.IsInside(map, x, y)}, dostępne: {DungeonMap.IsWalkable(map, x, y)}");
        }
    }

    private static void Task6()
    {
        char[,] map = DungeonMap.CreateSample();

        int width = map.GetLength(1);
        int height = map.GetLength(0);

        int walls = DungeonMap.CountSymbol(map, '#');
        int floors = DungeonMap.CountSymbol(map, '.');
        int treasures = DungeonMap.CountSymbol(map, '$');
        int exits = DungeonMap.CountSymbol(map, '>');

        Console.WriteLine($"Rozmiar: {width} x {height}");
        Console.WriteLine($"Ściany: {walls}");
        Console.WriteLine($"Podłoga: {floors}");
        Console.WriteLine($"Skarby: {treasures}");

        if (DungeonMap.TryFindSymbol(
                map, '>', out int exitX, out int exitY))
        {
            Console.WriteLine($"Wyjście: x={exitX}, y={exitY}");
        }
        else
        {
            Console.WriteLine("Nie znaleziono wyjścia.");
        }

        int total = walls + floors + treasures + exits;

        Console.WriteLine($"Suma symboli: {total}");
        Console.WriteLine($"Liczba pól: {map.Length}");
        Console.WriteLine($"Czy suma jest poprawna: {total == map.Length}");
    }

    private static void Task7()
    {
        char[,] map = DungeonMap.CreateSample();
        // TODO: zaprojektuj własną mapę projektu.
        MapRenderer.Print(map, PlayerX, PlayerY);
        MapRenderer.PrintLegend();
    }
}
