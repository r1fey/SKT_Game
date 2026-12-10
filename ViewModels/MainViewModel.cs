using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using game.Models;

namespace game.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    public const int ViewSize = 11;

    private readonly Dungeon _dungeon = new();

    public int Steps => _dungeon.Steps;

    public ObservableCollection<TileViewModel> Tiles { get; } = [];

    public MainViewModel()
    {
        for (var i = 0; i < ViewSize * ViewSize; i++)
            Tiles.Add(new TileViewModel());

        Refresh();
    }

    [RelayCommand]
    private void MoveUp() => Move(0, -1);

    [RelayCommand]
    private void MoveDown() => Move(0, 1);

    [RelayCommand]
    private void MoveLeft() => Move(-1, 0);

    [RelayCommand]
    private void MoveRight() => Move(1, 0);

    private void Move(int dx, int dy)
    {
        _dungeon.MoveCenter(dx, dy);
        Refresh();
    }

    private void Refresh()
    {
        OnPropertyChanged(nameof(Steps));
        var (view, index) = _dungeon.GetViewport(ViewSize);

        for (var y = 0; y < ViewSize; y++)
        for (var x = 0; x < ViewSize; x++)
            Tiles[y * ViewSize + x].SpriteId = SpriteIdFor(view[x, y], index[x, y]);
    }

    private static string SpriteIdFor(TileKind kind, int index) => kind switch
    {
        TileKind.Floor => $"floor_{index % 3}",
        TileKind.Wall => "wall",
        TileKind.Finish => "finish",
        _ => "void",
    };
}
