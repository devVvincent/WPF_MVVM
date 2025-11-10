using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WpfApp3.Models;
using WpfApp3.Services;

namespace WpfApp3.ViewsModels.Ucs
{
    public partial class UcEditPersonViewModel : ObservableObject
    {
        private readonly ProductService _productService;
        private readonly PersonService _personService;
        public bool IsNew;
        

        [ObservableProperty]
        private Person selectedPerson;

        [ObservableProperty]
        private NavigationService navService;

        [ObservableProperty]
        private List<Product> listOfProducts;

        public UcEditPersonViewModel(
            PersonService personService,
            ProductService productService,
            NavigationService navigation)
        {
            NavService = navigation;
            _personService = personService;
            _productService = productService;

            LoadProductsAsync();
        }

        public async Task LoadProductsAsync()
        {
            ListOfProducts = await _productService.GetAllAsync();
        }

        [RelayCommand]
        public async Task Save() 
        {
            SelectedPerson.Product = SelectedPerson.Product.Id == 0 ? null : SelectedPerson.Product;

            if (IsNew) await _personService.AddAsync(SelectedPerson);
            else await _personService.UpdateAsync(SelectedPerson);

            NavService.NavigateTo<UcPersonViewModel>();
        }

        [RelayCommand]
        public void Abort() 
        {
            NavService.NavigateTo<UcPersonViewModel>();
        }
    }
}
