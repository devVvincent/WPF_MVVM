using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Extensions.DependencyInjection;
using WpfApp3.Models;
using WpfApp3.Services;
using WpfApp3.ViewsModels.Ucs;

namespace WpfApp3.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        private readonly IServiceProvider _serviceProvider;

        [ObservableProperty]
        private NavigationService navService;

        public MainViewModel(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
            NavService = _serviceProvider.GetRequiredService<NavigationService>();
        }

        [RelayCommand]
        private void LoadPersonView()
        {
            NavService.NavigateTo<UcPersonViewModel>();
        }

        [RelayCommand]
        private void LoadHomeView()
        {
            NavService.ClearView();
        }
    }
}
