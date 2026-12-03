using System;
using System.Globalization;
using Avalonia.Data.Converters;

namespace game.Views;

public sealed class SpriteConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        value is string spriteId ? SpriteCache.Get(spriteId) : null;

    public object ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
