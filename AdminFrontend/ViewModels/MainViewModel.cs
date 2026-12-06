using CommunityToolkit.Mvvm.ComponentModel;

namespace AdminFrontend.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty] private ViewModelBase _currentPage;
}