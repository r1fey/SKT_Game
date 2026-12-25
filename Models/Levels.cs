using System;
using System.IO;
using Avalonia.Platform;

namespace game.Models;

public static class Levels
{
    private static readonly string[] Files = ["level_04", "level_01", "level_02", "level_03" ];

    public static int Count => Files.Length;

    public static Dungeon Load(int index)
    {
        var uri = new Uri($"avares://game/Assets/levels/{Files[index]}.txt");
        using var stream = AssetLoader.Open(uri);
        using var reader = new StreamReader(stream);

        return new Dungeon(reader.ReadToEnd());
    }
}
