using System.Collections.ObjectModel;
using System.Collections.Generic;
using A5_1.Models;
using A5_1.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Linq;

namespace A5_1.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<Plato> platos;

        [ObservableProperty]
        private Plato selectedPlato;

        // Ahora devuelve una lista de strings con los tipos de comida
        public IEnumerable<string> TiposComida => new List<string>
        {
            Tipo.China,
            Tipo.Americana,
            Tipo.Mexicana
        };

        partial void OnSelectedPlatoChanged(Plato value)
        {
            OnPropertyChanged(nameof(IsFormEnabled));
        }

        public bool IsFormEnabled => SelectedPlato != null;

        [RelayCommand]
        private void LimpiarSeleccion()
        {
            SelectedPlato = null;
        }

        public MainViewModel()
        {
            var service = new PlatoService();
            Platos = service.GetAll();
        }
    }
}
