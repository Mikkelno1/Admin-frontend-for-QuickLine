using System;
using AdminFrontend.Interfaces;
using AdminFrontend.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace AdminFrontend.Services;

public class NavigationService : INavigationService
{

    private readonly MainViewModel _mainViewModel;

    private readonly IServiceProvider _serviceProvider;

    public NavigationService(MainViewModel mainViewModel, IServiceProvider serviceProvider)
    {
        _mainViewModel = mainViewModel;
        _serviceProvider = serviceProvider;
    }

    public void NavigateTo<TViewModel>(User user) where TViewModel : ViewModelBase
    {
        var viewModel = _serviceProvider.GetService<TViewModel>();

        if (viewModel is AdminViewModel adminViewModel)
        {
            adminViewModel.User = user;
        }
        
        _mainViewModel.CurrentPage = viewModel;
    }

    public void Signout<TViewModel>() where TViewModel : ViewModelBase
    {
        var viewModel = _serviceProvider.GetService<TViewModel>();
        _mainViewModel.CurrentPage = viewModel;
    }
}