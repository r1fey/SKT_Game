using ReactiveUI;

namespace game.ViewModels;

public class TileViewModel : ViewModelBase
{
    private string _spriteId = "void";

    public string SpriteId
    {
        get => _spriteId;
        set => this.RaiseAndSetIfChanged(ref _spriteId, value);
    }
}
