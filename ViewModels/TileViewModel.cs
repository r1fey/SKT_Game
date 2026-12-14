using System.Collections.Generic;
using ReactiveUI;

namespace game.ViewModels;

public class TileViewModel : ViewModelBase
{
    private IReadOnlyList<string> _layers = [];
    private string? _frontSprite;

    public IReadOnlyList<string> Layers
    {
        get => _layers;
        set => this.RaiseAndSetIfChanged(ref _layers, value);
    }

    public string? FrontSprite
    {
        get => _frontSprite;
        set => this.RaiseAndSetIfChanged(ref _frontSprite, value);
    }
}