using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WpfApp3.Services
{
    public partial class NavigationService : ObservableObject
    {
        [ObservableProperty]
        private ObservableObject? currentViewModel;

        private readonly IServiceProvider _serviceProvider;

        public NavigationService(IServiceProvider serviceProvider)
        {
          _serviceProvider = serviceProvider;
        }

        public void NavigateTo<TViewModel>() 
            where TViewModel : ObservableObject 
        {
            var viewModel = _serviceProvider.GetService<TViewModel>();
            CurrentViewModel = viewModel;
        }

        public void NavigateTo<TViewModel>(Action<TViewModel> configure)
            where TViewModel : ObservableObject
        {
            var vm = _serviceProvider.GetRequiredService<TViewModel>();
            configure(vm); // ex: passer SelectedPerson
            CurrentViewModel = vm;  
        }

        public void ClearView()
        {
            CurrentViewModel = null;
        }
    }
}
