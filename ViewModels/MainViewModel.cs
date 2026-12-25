using System;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Reactive;
using System.Reactive.Disposables;
using System.Reactive.Linq;
using game.Models;
using ReactiveUI;

namespace game.ViewModels;

public class MainViewModel : ViewModelBase
{
    public const int ViewSize = 11;

    private Dungeon _dungeon;
    private int _levelIndex;
    private int? _shortestPath;

    private int _steps;
    private bool _isMenuOpen;
    private bool _isLevelComplete;
    private int _resultLevel;
    private int _resultSteps;
    private int? _resultShortest;
    private bool _facingLeft;

    // подписка на фоновый BFS текущего уровня; при смене уровня старый счёт отменяется
    private readonly SerialDisposable _shortestPathRequest = new();

    private readonly ObservableAsPropertyHelper<string> _characterSprite;
    private readonly ObservableAsPropertyHelper<string> _resultShortestText;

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

    public bool IsLevelComplete
    {
        get => _isLevelComplete;
        private set => this.RaiseAndSetIfChanged(ref _isLevelComplete, value);
    }

    public int ResultLevel
    {
        get => _resultLevel;
        private set => this.RaiseAndSetIfChanged(ref _resultLevel, value);
    }

    public int ResultSteps
    {
        get => _resultSteps;
        private set => this.RaiseAndSetIfChanged(ref _resultSteps, value);
    }

    // null — BFS ещё не досчитал
    public int? ResultShortest
    {
        get => _resultShortest;
        private set => this.RaiseAndSetIfChanged(ref _resultShortest, value);
    }

    public string ResultShortestText => _resultShortestText.Value;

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
    public ReactiveCommand<Unit, Unit> Next { get; }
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

        ToggleMenu = ReactiveCommand.Create(() =>
        {
            if (!IsLevelComplete) IsMenuOpen = !IsMenuOpen;
        });

        Next = ReactiveCommand.Create(() =>
        {
            IsLevelComplete = false;
            LoadLevel((_levelIndex + 1) % Levels.Count);
        });

        Restart = ReactiveCommand.Create(() =>
        {
            IsMenuOpen = false;
            LoadLevel(_levelIndex);
        });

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

        _resultShortestText = this.WhenAnyValue(x => x.ResultShortest)
            .Select(moves => moves is null
                ? "Кратчайший путь: считаю…"
                : $"Кратчайший путь: {moves}")
            .ToProperty(this, nameof(ResultShortestText));

        LoadLevel(0);
    }

    [MemberNotNull(nameof(_dungeon))]
    private void LoadLevel(int index)
    {
        _levelIndex = index;
        _dungeon = Levels.Load(index);

        _shortestPath = null;
        ResultShortest = null;

        // уровень уже играбелен, эталонный путь досчитается в фоне
        _shortestPathRequest.Disposable = Observable
            .FromAsync(_dungeon.ShortestPathAsync)
            .ObserveOn(RxApp.MainThreadScheduler)
            .Subscribe(OnShortestPath);

        Steps = 0;
        Refresh();
    }

    private void OnShortestPath(int moves)
    {
        _shortestPath = moves;

        // уровень могли пройти раньше, чем BFS закончил — дописываем в уже открытый экран итогов
        if (IsLevelComplete) ResultShortest = moves;
    }

    private bool Move(int dx, int dy)
    {
        if (IsMenuOpen || IsLevelComplete) return false;
        if (dx != 0) FacingLeft = dx < 0;
        if (!_dungeon.MoveCenter(dx, dy)) return false;

        Steps++;
        Refresh();

        if (_dungeon.IsFinished)
        {
            ResultLevel = _levelIndex + 1;
            ResultSteps = Steps;
            ResultShortest = _shortestPath;
            IsLevelComplete = true;
        }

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
