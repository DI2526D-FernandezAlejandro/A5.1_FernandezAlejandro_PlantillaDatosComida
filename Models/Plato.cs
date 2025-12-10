using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;

namespace A5_1.Models
{
    // Clase con constantes para los tipos de comida
    public static class Tipo
    {
        public const string China = "China";
        public const string Americana = "Americana";
        public const string Mexicana = "Mexicana";
    }

    public partial class Plato : ObservableObject
    {
        [ObservableProperty] private string nombre;
        [ObservableProperty] private string imagen;
        [ObservableProperty] private string tipo;
        [ObservableProperty] private bool gluten;
        [ObservableProperty] private bool soja;
        [ObservableProperty] private bool leche;
        [ObservableProperty] private bool sulfitos;

        public Plato(string nombre, string imagen, string tipo, bool gluten, bool soja, bool leche, bool sulfitos)
        {
            Nombre = nombre;
            Imagen = imagen;
            Tipo = tipo;
            Gluten = gluten;
            Soja = soja;
            Leche = leche;
            Sulfitos = sulfitos;
        }

        public Plato() { }

        // Lista de alérgenos para la tarjeta
        public ObservableCollection<Alergeno> ListaAlergenos
        {
            get
            {
                var lista = new ObservableCollection<Alergeno>();
                if (Gluten) lista.Add(new Alergeno("Gluten", @"..\Assets\gluten.png"));
                if (Soja) lista.Add(new Alergeno("Soja", @"..\Assets\soybean.png"));
                if (Leche) lista.Add(new Alergeno("Leche", @"..\Assets\milk.png"));
                if (Sulfitos) lista.Add(new Alergeno("Sulfitos", @"..\Assets\sulfide.png"));
                return lista;
            }
        }

        
        public string Bandera
        {
            get
            {
                return Tipo switch
                {
                    "China" => @"..\Assets\china.png",
                    "Americana" => @"..\Assets\usa.png",
                    "Mexicana" => @"..\Assets\mexico.png",
                    _ => ""
                };
            }
        }
        partial void OnTipoChanged(string value)
        {
            OnPropertyChanged(nameof(Bandera));
        }
        // Notificar cambios de ListaAlergenos cuando cambia cualquier alérgeno
        partial void OnGlutenChanged(bool value) => OnPropertyChanged(nameof(ListaAlergenos));
        partial void OnSojaChanged(bool value) => OnPropertyChanged(nameof(ListaAlergenos));
        partial void OnLecheChanged(bool value) => OnPropertyChanged(nameof(ListaAlergenos));
        partial void OnSulfitosChanged(bool value) => OnPropertyChanged(nameof(ListaAlergenos));
    }
    public class Alergeno
    {
        public string Nombre { get; set; }
        public string Icono { get; set; }

        public Alergeno(string nombre, string icono)
        {
            Nombre = nombre;
            Icono = icono;
        }
    }
}
