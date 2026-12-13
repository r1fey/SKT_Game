using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using game.Models;
using ReactiveUI;

namespace game.ViewModels;

public class MainViewModel : ViewModelBase
{
    public const int ViewSize = 11;

    private readonly Dungeon _dungeon = new();
    private readonly ObservableAsPropertyHelper<int> _steps;

    public int Steps => _steps.Value;

    public ObservableCollection<TileViewModel> Tiles { get; } = [];

    public ReactiveCommand<Unit, bool> MoveUp { get; }
    public ReactiveCommand<Unit, bool> MoveDown { get; }
    public ReactiveCommand<Unit, bool> MoveLeft { get; }
    public ReactiveCommand<Unit, bool> MoveRight { get; }

    public MainViewModel()
    {
        for (var i = 0; i < ViewSize * ViewSize; i++)
            Tiles.Add(new TileViewModel());

        MoveUp = ReactiveCommand.Create(() => Move(0, -1));
        MoveDown = ReactiveCommand.Create(() => Move(0, 1));
        MoveLeft = ReactiveCommand.Create(() => Move(-1, 0));
        MoveRight = ReactiveCommand.Create(() => Move(1, 0));

        _steps = Observable
            .Merge(MoveUp, MoveDown, MoveLeft, MoveRight)
            .Where(moved => moved)
            .Scan(0, (count, _) => count + 1)
            .ToProperty(this, x => x.Steps, initialValue: 0);


        Refresh();
    }

    private bool Move(int dx, int dy)
    {
        if (!_dungeon.MoveCenter(dx, dy)) return false;

        Refresh();
        return true;
    }

    private void Refresh()
    {
        var (view, index) = _dungeon.GetViewport(ViewSize);

        for (var y = 0; y < ViewSize; y++)
        for (var x = 0; x < ViewSize; x++)
            Tiles[y * ViewSize + x].SpriteId = SpriteIdFor(view[x, y], index[x, y]);
    }

    private static string SpriteIdFor(TileKind kind, int index) => kind switch
    {
        TileKind.Floor => $"floors/floor_{index}",
        TileKind.Wall => "walls/wall_MB",
        TileKind.Finish => "floors/floor_finish",
        _ => "void",
    };
}
