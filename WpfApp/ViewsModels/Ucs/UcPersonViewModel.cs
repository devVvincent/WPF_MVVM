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
    public partial class UcPersonViewModel : ObservableObject
    {
        [ObservableProperty]
        private NavigationService navService;

        [ObservableProperty]
        public Person selectedObject;

        [ObservableProperty]
        public ObservableCollection<Person> listOfObjects;

        private readonly PersonService _personService;
        private readonly ProductService _productService;

        public UcPersonViewModel(PersonService personService, ProductService productService, NavigationService navService)
        {
            _personService = personService;
            _productService = productService;
            NavService = navService;

            _ = LoadPeopleAsync();
        }

        public async Task LoadPeopleAsync() 
        {
            ListOfObjects = new ObservableCollection<Person>( await _personService.GetAllAsyncWithProductName() );
        }

        #region Command
        
        #region ADD
        [RelayCommand]
        public void AddObject()
        {
            NavService.NavigateTo<UcEditPersonViewModel>(ViewModel => 
            {
                ViewModel.SelectedPerson = new Person();
                ViewModel.IsNew = true;
            });
        }
        #endregion

        #region UPDATE
        [RelayCommand(CanExecute = nameof(CanExecuteUpdateObject))]
        public void UpdateObject()
        {
            NavService.NavigateTo<UcEditPersonViewModel>(ViewModel =>
            {
                ViewModel.SelectedPerson = SelectedObject;
                ViewModel.IsNew = false;
            });
        }

        private bool CanExecuteUpdateObject() => SelectedObject != null;
        #endregion

        #region DELETE
        [RelayCommand(CanExecute = nameof(CanExecuteDeleteObject))]
        public async Task DeleteObject()
        {
            await _personService.DeleteAsync(SelectedObject);
        }

        private bool CanExecuteDeleteObject()
        {
            return SelectedObject != null;
        }
        #endregion

        partial void OnSelectedObjectChanged(Person value)
        {
            UpdateObjectCommand.NotifyCanExecuteChanged();
            DeleteObjectCommand.NotifyCanExecuteChanged();
        }

        #endregion


        // Gerer update save
        // Ajouter un produit a personne avec comboBox
        // Ajouter la injeciton dependance
        // Afficher uniquement des propriétées sur le dataGrid





    }
}
