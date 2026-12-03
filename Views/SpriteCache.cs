using System;
using System.Collections.Generic;
using Avalonia.Media.Imaging;
using Avalonia.Platform;

namespace game.Views;

public static class SpriteCache
{
    private static readonly Dictionary<string, Bitmap> Loaded = new();

    public static Bitmap Get(string spriteId)
    {
        if (Loaded.TryGetValue(spriteId, out var cached))
            return cached;

        var uri = new Uri($"avares://game/Assets/{spriteId}.png");
        using var stream = AssetLoader.Open(uri);

        var bitmap = new Bitmap(stream);
        Loaded[spriteId] = bitmap;

        return bitmap;
    }
}
