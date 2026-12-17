using System;
using System.Collections.ObjectModel;
using System.Reactive;
using System.Reactive.Linq;
using game.Models;
using ReactiveUI;

namespace game.ViewModels;

public class MainViewModel : ViewModelBase
{
    public const int ViewSize = 11;

    private Dungeon _dungeon = new();
    private int _steps;
    private bool _isMenuOpen;
    private bool _facingLeft;

    private readonly ObservableAsPropertyHelper<string> _characterSprite;

    public int Steps
    {
        get => _steps;
        private set => this.RaiseAndSetIfChanged(ref _steps, value);
    }

    public bool IsMenuOpen
    {
        get => _isMenuOpen;
        private set => this.RaiseAndSetIfChanged(ref _isMenuOpen, value);
    }

    public bool FacingLeft
    {
        get => _facingLeft;
        private set => this.RaiseAndSetIfChanged(ref _facingLeft, value);
    }

    public string CharacterSprite => _characterSprite.Value;

    public ObservableCollection<TileViewModel> Tiles { get; } = [];

    public ReactiveCommand<Unit, bool> MoveUp { get; }
    public ReactiveCommand<Unit, bool> MoveDown { get; }
    public ReactiveCommand<Unit, bool> MoveLeft { get; }
    public ReactiveCommand<Unit, bool> MoveRight { get; }

    public ReactiveCommand<Unit, Unit> ToggleMenu { get; }
    public ReactiveCommand<Unit, Unit> Restart { get; }
    public ReactiveCommand<Unit, Unit> Exit { get; }

    public MainViewModel(Action? exit = null)
    {
        for (var i = 0; i < ViewSize * ViewSize; i++)
            Tiles.Add(new TileViewModel());

        MoveUp = ReactiveCommand.Create(() => Move(0, -1));
        MoveDown = ReactiveCommand.Create(() => Move(0, 1));
        MoveLeft = ReactiveCommand.Create(() => Move(-1, 0));
        MoveRight = ReactiveCommand.Create(() => Move(1, 0));

        ToggleMenu = ReactiveCommand.Create(() => { IsMenuOpen = !IsMenuOpen; });
        Restart = ReactiveCommand.Create(() => { });
        Exit = ReactiveCommand.Create(() => exit?.Invoke());

        var moved = Observable
            .Merge(MoveUp, MoveDown, MoveLeft, MoveRight)
            .Where(m => m)
            .Select(_ => Unit.Default);

        var idle = SpriteAnimation.CharacterIdle;
        var run = SpriteAnimation.CharacterRun;

        var idleFrames = Observable
            .Interval(idle.FrameDuration, RxApp.MainThreadScheduler)
            .Select(idle.Frame);

        _characterSprite = this.WhenAnyValue(x => x.Steps)
            .Skip(1)
            .Select(step => Observable.Return(run.Frame(step))
                    .Concat(Observable.Timer(run.FrameDuration, RxApp.MainThreadScheduler)
                    .SelectMany(_ => idleFrames)))
            .StartWith(idleFrames)
            .Switch()
            .ToProperty(this, nameof(CharacterSprite), idle.Frame(0));

        Refresh();
    }

    private bool Move(int dx, int dy)
    {
        if (IsMenuOpen) return false;
        if (dx != 0) FacingLeft = dx < 0;
        if (!_dungeon.MoveCenter(dx, dy)) return false;

        Steps++;
        Refresh();
        return true;
    }

    private void Refresh()
    {
        var half = ViewSize / 2;

        for (var y = 0; y < ViewSize; y++)
        {
            for (var x = 0; x < ViewSize; x++)
            {
                var mapX = _dungeon.CenterX - half + x;
                var mapY = _dungeon.CenterY - half + y;
                var tile = Tiles[y * ViewSize + x];

                tile.Layers = TileSprites.Back(_dungeon, mapX, mapY);
                tile.FrontSprite = TileSprites.Front(_dungeon, mapX, mapY);
            }
        }
    }
}
