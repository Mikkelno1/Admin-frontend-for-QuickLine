using AdminFrontend.ViewModels;

namespace AdminFrontend.Interfaces;

public interface INavigationService
{
    void NavigateTo<TViewModel>(User user) where TViewModel : ViewModelBase;
    public void Signout<TViewModel>() where TViewModel : ViewModelBase;
}