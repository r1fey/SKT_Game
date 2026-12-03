using CommunityToolkit.Mvvm.ComponentModel;

namespace game.ViewModels;

public partial class TileViewModel : ViewModelBase
{
    [ObservableProperty]
    public partial string SpriteId { get; set; } = "void";
}
