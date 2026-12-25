using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace game.Models;

public enum TileKind
{
    Void,
    Floor,
    Wall,
    Finish,
}

public sealed class Dungeon
{
    private static readonly (int X, int Y)[] Directions = [(0, -1), (0, 1), (-1, 0), (1, 0)];

    private readonly TileKind[,] _tiles;

    public int Width { get; }
    public int Height { get; }

    public int StartX { get; }
    public int StartY { get; }

    public int CenterX { get; private set; }
    public int CenterY { get; private set; }

    public bool IsFinished => this[CenterX, CenterY] == TileKind.Finish;

    // Первая строка — "ширина высота", далее сетка:
    // '#' стена, '.' пол, '*' выход, '@' старт, остальное пустота.
    public Dungeon(string map)
    {
        var lines = map.Split('\n');
        var size = lines[0].Split(' ');

        Width = int.Parse(size[0]);
        Height = int.Parse(size[1]);

        _tiles = new TileKind[Width, Height];

        for (var y = 0; y < Height; y++)
        for (var x = 0; x < Width; x++)
        {
            var symbol = lines[y + 1][x];

            if (symbol == '@') (StartX, StartY) = (x, y);

            _tiles[x, y] = symbol switch
            {
                '#' => TileKind.Wall,
                '.' or '@' => TileKind.Floor,
                '*' => TileKind.Finish,
                _ => TileKind.Void,
            };
        }

        CenterX = StartX;
        CenterY = StartY;
    }

    public TileKind this[int x, int y] =>
        x >= 0 && x < Width && y >= 0 && y < Height ? _tiles[x, y] : TileKind.Void;

    public (TileKind[,], int[,]) GetViewport(int size)
    {
        var half = size / 2;
        var view = new TileKind[size, size];
        var index = new int[size, size];

        for (var y = 0; y < size; y++)
        {
            for (var x = 0; x < size; x++)
            {
                int map_x = CenterX - half + x;
                int map_y = CenterY - half + y;
                view[x, y] = this[map_x, map_y];
                index[x, y] = view[x, y] switch
                {
                    TileKind.Floor => ((map_x) ^ (map_y)) % 3 + 1,
                    _ => 0,
                };
            }
        }

        return (view, index);
    }

    public bool MoveCenter(int dx, int dy)
    {
        var newX = CenterX + dx;
        var newY = CenterY + dy;

        if (this[newX, newY] is not (TileKind.Floor or TileKind.Finish)) return false;

        CenterX = newX;
        CenterY = newY;
        return true;
    }


    public Task<int> ShortestPathAsync(CancellationToken token = default) =>
        Task.Run(() => ShortestPath(token), token);

    // Кратчайший путь от старта до выхода в ходах; -1, если выхода нет.
    public int ShortestPath(CancellationToken token = default)
    {
        var distance = new int[Width, Height];
        var queue = new Queue<(int X, int Y)>();

        distance[StartX, StartY] = 1;
        queue.Enqueue((StartX, StartY));

        while (queue.Count > 0)
        {
            token.ThrowIfCancellationRequested();

            var (x, y) = queue.Dequeue();

            if (this[x, y] == TileKind.Finish) return distance[x, y] - 1;

            foreach (var (dx, dy) in Directions)
            {
                var (nextX, nextY) = (x + dx, y + dy);

                if (this[nextX, nextY] is not (TileKind.Floor or TileKind.Finish)) continue;
                if (distance[nextX, nextY] != 0) continue;

                distance[nextX, nextY] = distance[x, y] + 1;
                queue.Enqueue((nextX, nextY));
            }
        }

        return -1;
    }
}
