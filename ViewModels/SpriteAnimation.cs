using System;

namespace game.ViewModels;

// Покадровая анимация: кадры лежат как Assets/{Prefix}{1..Frames}.png
public sealed record SpriteAnimation(string Prefix, int Frames, double Fps)
{
    public static readonly SpriteAnimation CharacterIdle = new("char/chesnok_afk", 8, 8);
    public static readonly SpriteAnimation CharacterRun = new("char/chesnok_run", 8, 8);

    public TimeSpan FrameDuration => TimeSpan.FromSeconds(1 / Fps);

    public string Frame(long tick) => $"{Prefix}{tick % Frames + 1}";
}
