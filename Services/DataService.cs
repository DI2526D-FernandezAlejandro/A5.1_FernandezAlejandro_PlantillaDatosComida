using System.Collections.ObjectModel;
using A5_1.Models;

namespace A5_1.Services
{
    public static class DataService
    {
        public static ObservableCollection<Plato> GetSamples()
        {
            ObservableCollection<Plato> lista = new ObservableCollection<Plato>();

            lista.Add(new Plato("Hamburguesa", @"..\Assets\burguer.jpg", Tipo.Americana, true, false, true, true));
            lista.Add(new Plato("Dumplings", @"..\Assets\dumplings.jpg", Tipo.China, true, true, false, false));
            lista.Add(new Plato("Tacos", @"..\Assets\tacos.jpg", Tipo.Mexicana, true, false, false, true));
            lista.Add(new Plato("Cerdo agridulce", @"..\Assets\cerdoagridulce.jpg", Tipo.China, true, true, false, true));
            lista.Add(new Plato("Hot dogs", @"..\Assets\hotdog.jpg", Tipo.Americana, true, true, true, true));
            lista.Add(new Plato("Fajitas", @"..\Assets\fajitas.jpg", Tipo.Mexicana, true, false, false, true));

            return lista;
        }
    }
}
